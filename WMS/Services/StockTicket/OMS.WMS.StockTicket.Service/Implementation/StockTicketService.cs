using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using System.Linq.Expressions;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
//using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Enums;
using OMS.WMS.StockTicket.Service.Interface;
using System;
using System.Data.Common;
using System.Data;
using Microsoft.Data.SqlClient;


namespace OMS.WMS.StockTicket.Service.Implementation;

public class StockTicketService : IStockTicketService
{
    private readonly OMSWMSDbContext context;
    private readonly IRepositoryService<BuildingBlocks.Domain.Entities.StockTicket> _stockTicketRepository;
    private readonly IRepositoryService<StockTicketType> _stockTicketTypeRepository;
    private readonly IRepositoryService<StockTicketStatusChange> _stockTicketStatusChangeRepository;
    private readonly IRepositoryService<StockTicketStatus> _stockTicketStatusRepository;
    private readonly IRepositoryService<StockTicketItem> _stockTicketItemRepository;
    private readonly IRepositoryService<StockTicketItemStatus> _stockTicketItemStatusRepository;
    private readonly IRepositoryService<Warehouse> _warehouseRepository;
    public StockTicketService(
                        OMSWMSDbContext ctxt,
                        IRepositoryService<BuildingBlocks.Domain.Entities.StockTicket> stockTicketRepository,
                        IRepositoryService<StockTicketType> stockTicketTypeRepository,
                        IRepositoryService<StockTicketStatusChange> stockTicketStatusChangeRepository,
                        IRepositoryService<StockTicketStatus> stockTicketStatusRepository,
                        IRepositoryService<StockTicketItem> stockTicketItemRepository,
                        IRepositoryService<StockTicketItemStatus> stockTicketItemStatusRepository,
                        IRepositoryService<Warehouse> warehouseRepository)
    {
        this.context = ctxt;
        this._stockTicketRepository = stockTicketRepository;
        _stockTicketTypeRepository = stockTicketTypeRepository;
        _stockTicketStatusChangeRepository = stockTicketStatusChangeRepository;
        _stockTicketStatusRepository = stockTicketStatusRepository;
        _stockTicketItemRepository = stockTicketItemRepository;
        _stockTicketItemStatusRepository = stockTicketItemStatusRepository;
        _warehouseRepository = warehouseRepository;
    }
    
    public async Task<BuildingBlocks.Domain.Entities.StockTicket?> GetStockTicketById(Guid id)
    {
        return await _stockTicketRepository.GetByKeyAsync(filter: e => e.Id == id, includeFunc: query => query.ExtendStockTicketsIncludes());
    }
    public async Task<BuildingBlocks.Domain.Entities.StockTicket?> GetStockTicketByJobCardId(Guid id, CancellationToken token = default)
    {
        return await _stockTicketRepository.GetByKeyAsync(filter: m => m.JobCards.All(j => j.Id == id), includeFunc: query => query.ExtendStockTicketsIncludes());
    }
    public async Task<Guid> InsertAsync(BuildingBlocks.Domain.Entities.StockTicket model, CancellationToken token = default)
    {
        model.Id = Guid.NewGuid();
        model.IsActive = true;
        model.StockTicketStatusId = 1;
        var instance = await this.context.StockTickets.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance == null)
        {
            var stockTicketType = await this.context.StockTicketTypes.AsNoTracking().FirstOrDefaultAsync(c => c.Id == model.StockTicketTypeId);

            if (stockTicketType?.Code == "AUD")
            {
                if (model.FromWarehouseId != model.ToWarehouseId)
                {
                    throw new InvalidDataException("Stock Audit From Warehouse must be the same as the To Warehouse!");
                }

                var warehouse = await this.context.Warehouses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == model.FromWarehouseId);
                if (warehouse.IsLocked)
                {
                    throw new InvalidDataException("Warehouse is already Locked for Stock Audit!");
                };
            }

                this.context.StockTickets.Add(model);
            if (await this.context.SaveChangesAsync() == 1)
            {
                var statusChange = new StockTicketStatusChange
                {
                    IsActive = true,
                    StockTicketId = model.Id,
                    StockTicketStatusId = model.StockTicketStatusId,
                    SortId = 1,
                    Created = model.Created,
                    CreatedBy = model.CreatedBy,
                    IsDeleted = false
                };

                _ = await _stockTicketStatusChangeRepository.InsertAsync(statusChange);

                if (stockTicketType?.Code == "AUD")
                {
                    var warehouse = await this.context.Warehouses.FirstOrDefaultAsync(c => c.Id == model.FromWarehouseId);
                    warehouse.IsLocked = true;
                    warehouse.Modified = DateTimeOffset.Now;
                    warehouse.ModifiedBy = model.CreatedBy;

                    var updatestatus = await _warehouseRepository.UpdateAsync(warehouse);

                    await context.SaveChangesAsync();
                }
            }

            return model.Id;
        }

        throw new InvalidDataException("An existing record match was found, insert failed!");
    }
    public async Task<bool> UpdateAsync(BuildingBlocks.Domain.Entities.StockTicket model, CancellationToken token = default)
    {
        var instance = await this.context.StockTickets.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance != null)
        {
            model.Adapt(instance);
            return await this.context.SaveChangesAsync() > 0;
        }

        throw new InvalidDataException("No matching record for specified Id, update failed!");
    }
    public async Task<bool> DeleteAsync(Guid id, CancellationToken token = default)
    {
        var instance = await this.context.StockTickets.SingleOrDefaultAsync(m => m.Id == id);
        if (instance != null)
        {
            this.context.StockTickets.Remove(instance);

            return await this.context.SaveChangesAsync() > 0;
        }

        throw new InvalidDataException("No matching record for specified Id, delete failed!");
    }

    public async Task<PageData<BuildingBlocks.Domain.Entities.StockTicket>> GetAllStockTickets(PaginationModel pagination, GetStockTicketsFilter filter, CancellationToken token = default)
    {
        Expression<Func<BuildingBlocks.Domain.Entities.StockTicket, bool>> query_filter = BuildFilterParams(filter);
        return await this._stockTicketRepository.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendStockTicketsIncludes(),
                                pagination.SortBy, token);
    }

    private static Expression<Func<BuildingBlocks.Domain.Entities.StockTicket, bool>> BuildFilterParams(GetStockTicketsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        Expression<Func<BuildingBlocks.Domain.Entities.StockTicket, bool>> predicate = e => true;

        if (filter.FromWarehouseId.HasValue && filter.FromWarehouseId.Value != null)
        {
            predicate = predicate.And(e => e.FromWarehouseId == filter.FromWarehouseId.Value);
        }

        if (filter.ToWarehouseId.HasValue && filter.ToWarehouseId.Value != null)
        {
            predicate = predicate.And(e => e.ToWarehouseId == filter.ToWarehouseId.Value);
        }

        if (filter.StockTicketTypeId.HasValue && filter.StockTicketTypeId.Value != null)
        {
            predicate = predicate.And(e => e.StockTicketTypeId == filter.StockTicketTypeId.Value);
        }

        if (filter.StockTicketStatusId.HasValue && filter.StockTicketStatusId.Value != null)
        {
            predicate = predicate.And(e => e.StockTicketStatusId == filter.StockTicketStatusId.Value);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e => e.Description.Contains(filter.TryMatch));
        }

        if (!string.IsNullOrEmpty(filter.Description))
        {
            predicate = predicate.And(e => e.Description.Contains(filter.Description));
        }

        if (!string.IsNullOrEmpty(filter.TrackingNo))
        {
            predicate = predicate.And(e => e.TrackingNo.Contains(filter.TrackingNo));
        }

        if (!string.IsNullOrEmpty(filter.TicketNo))
        {
            predicate = predicate.And(e => e.TicketNo.Contains(filter.TicketNo));
        }

        if (filter.IsActive.HasValue && filter.IsActive.Value != null)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (!string.IsNullOrEmpty(filter.FromWarehouseName))
        {
            predicate = predicate.And(e => e.FromWarehouse.Description.Contains(filter.FromWarehouseName));
        }

        if (!string.IsNullOrEmpty(filter.ToWarehouseName))
        {
            predicate = predicate.And(e => e.ToWarehouse.Description.Contains(filter.ToWarehouseName));
        }

        return predicate;
    }

    public async Task<List<StockTicketType>> GetAllStockTicketTypes(CancellationToken token = default)
    {
        return await _stockTicketTypeRepository.GetAsync(filter: e => e.IsActive);
    }

    public async Task<IEnumerable<StockTicketStatus>> GetAllStockTicketStatusesAsync()
        => await _stockTicketStatusRepository.GetAsync(filter: e => e.IsActive);

    public async Task<BuildingBlocks.Domain.Entities.StockTicket> CreateStockTicket(BuildingBlocks.Domain.Entities.StockTicket stockTicket)
    {
        if (stockTicket == null)
            throw new ArgumentNullException(nameof(stockTicket));

        stockTicket.Id = Guid.NewGuid();
        stockTicket.IsActive = true;
        stockTicket.StockTicketStatusId = 1;

        await context.StockTickets.AddAsync(stockTicket);
        await context.SaveChangesAsync();

        return stockTicket;
    }

    public async Task<bool> UpdateStockTicket(BuildingBlocks.Domain.Entities.StockTicket stockTicket)
    {
        if (stockTicket == null)
            throw new ArgumentNullException(nameof(stockTicket));

        var updatestatus = await _stockTicketRepository.UpdateAsync(stockTicket);

        await context.SaveChangesAsync();
        return updatestatus;
    }

    public async Task<StockTicketItem> CreateStockTicketItem(StockTicketItem stockTicketItem)
    {
        if (stockTicketItem == null)
            throw new ArgumentNullException(nameof(stockTicketItem));

        var inventory = context.Inventories.Where(a => a.Id == stockTicketItem.InventoryId).FirstOrDefault();

        if (inventory != null && inventory.QtyOnHand < stockTicketItem.Quantity)
            throw new Exception("Quantity on hand is less than quantity requested");

        stockTicketItem.Id = Guid.NewGuid();
        stockTicketItem.IsActive = true;

        await context.StockTicketItems.AddAsync(stockTicketItem);
        await context.SaveChangesAsync();

        return stockTicketItem;
    }

    public async Task<IEnumerable<StockTicketItem>> GetAllStockTicketItems(Guid stockTicketId)
    => await _stockTicketItemRepository.GetAsync(filter: x => x.StockTicketId == stockTicketId);
    public async Task<StockTicketItem?> GetStockTicketItemById(Guid stockTicketItemId)
        => await _stockTicketItemRepository.GetByKeyAsync(filter: x => x.Id == stockTicketItemId, includeFunc: x => x.Include(a => a.Inventory).ThenInclude(a => a.Product));

    public async Task<IEnumerable<StockTicketItemStatus>> GetStockTicketItemStatuses()
    => await _stockTicketItemStatusRepository.GetAsync(filter: x => x.IsActive);

    public async Task<bool> UpdateStockTicketItem(StockTicketItem stockTicketItem)
    {
        if (stockTicketItem == null)
            throw new ArgumentNullException(nameof(stockTicketItem));

        var updatestatus = await _stockTicketItemRepository.UpdateAsync(stockTicketItem);

        await context.SaveChangesAsync();
        return updatestatus;
    }

    public async Task<List<BuildingBlocks.Domain.Entities.StockTicket>> GetAllAsync(CancellationToken token = default)
    {
        return await this.context.StockTickets
                                        .Where(m => m.IsActive.Value)
                                        .ToListAsync(token);
    }
    public async Task<BuildingBlocks.Domain.Entities.StockTicket?> GetAsync(Guid id, CancellationToken token = default)
    {
        return await _stockTicketRepository.GetByKeyAsync(filter: e => e.Id == id, includeFunc: query => query.ExtendStockTicketsIncludes());
    }

    public async Task<PageData<StockTicketItem>> GetAllStockTicketItemsAsync(Guid stockTicketId, PaginationModel Pagination, GetStockTicketItemsFilter filter, CancellationToken token = default)
    {
        filter.StockTicketId = stockTicketId;
        Expression<Func<StockTicketItem, bool>> query_filter = BuildFilterParams(filter);
        return await _stockTicketItemRepository.GetPagedAsync(
                                Pagination, query_filter,
                                query => query.Include(e => e.Inventory)
                                              .Include(e => e.Inventory.Product)
                                              .Include(e => e.StockTicket)
                                              .Include(e => e.StockTicketItemStatus),
                                Pagination.SortBy, token);
    }

    private static Expression<Func<StockTicketItem, bool>> BuildFilterParams(GetStockTicketItemsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<StockTicketItem, bool>> predicate = e => true;

        if (filter.StockTicketId.HasValue && filter.StockTicketId.Value != Guid.Empty)
            predicate = predicate.And(e => e.StockTicketId == filter.StockTicketId.Value);

        if (filter.InventoryId.HasValue && filter.InventoryId.Value != Guid.Empty)
            predicate = predicate.And(e => e.InventoryId == filter.InventoryId.Value);

        if (filter.StockTicketItemStatusId.HasValue && filter.StockTicketItemStatusId > 0)
        {
            predicate = predicate.And(e => e.StockTicketItemStatusId == filter.StockTicketItemStatusId.Value);
        }

        if (filter.IsActive.IsNotNull() && filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }
        if (filter.IsDeleted.IsNotNull() && filter.IsDeleted.HasValue)
        {
            predicate = predicate.And(e => e.IsDeleted == filter.IsDeleted.Value);
        }

        if (filter.Quantity.HasValue && filter.Quantity > 0)
        {
            predicate = predicate.And(e => e.Quantity == filter.Quantity.Value);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e => e.StockTicket.Description.Contains(filter.TryMatch));
        }

        if (!string.IsNullOrEmpty(filter.StockTicketDescription))
        {
            predicate = predicate.And(e => e.StockTicket.Description.Contains(filter.StockTicketDescription));
        }

        if (!string.IsNullOrEmpty(filter.ProductName))
        {
            predicate = predicate.And(e => e.Inventory.Product.Description.Contains(filter.ProductName));
        }

        return predicate;
    }

    public async Task<bool> DeleteStockTicketItemAsync(Guid id, CancellationToken token = default)
    {
        var instance = await this.context.StockTicketItems.SingleOrDefaultAsync(m => m.Id == id);
        if (instance != null)
        {
            this.context.StockTicketItems.Remove(instance);

            return await this.context.SaveChangesAsync() > 0;
        }

        throw new InvalidDataException("No matching record for specified Id, delete failed!");
    }

    public async Task<int> GetTotalOfAssignedStockTicketsToFAFromOrToWarehouseByWarehouseIdAsync(Guid warehouseId)
    {
        int total = 0;
        using (DbCommand cmd = this.context.Database.GetDbConnection().CreateCommand())
        {
            cmd.CommandText = "SELECT dbo.fn_GetTotalOfAssignedStockTicketsToFAFromOrToWarehouse(@warehouseId)";

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@warehouseId";
            param1.SqlDbType = SqlDbType.UniqueIdentifier;
            param1.Value = warehouseId;

            // pass parameter to the SQL Command
            cmd.Parameters.Add(param1);

            await this.context.Database.OpenConnectionAsync();
            total = (int)await cmd.ExecuteScalarAsync();
            await this.context.Database.CloseConnectionAsync();
        }

        return total;
    }
}
