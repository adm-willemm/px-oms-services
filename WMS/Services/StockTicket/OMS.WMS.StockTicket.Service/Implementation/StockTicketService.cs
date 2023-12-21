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


namespace OMS.WMS.StockTicket.Service.Implementation;

public class StockTicketService : IStockTicketService
{
    private readonly OMSWMSDbContext context;
    private readonly IRepositoryService<BuildingBlocks.Domain.Entities.StockTicket> _stockTicketRepository;
    private readonly IRepositoryService<StockTicketType> _stockTicketTypeRepository;
    private readonly IRepositoryService<StockTicketStatusChange> _stockTicketStatusChangeRepository;
    private readonly IRepositoryService<StockTicketStatus> _stockTicketStatusRepository;
    public StockTicketService(
                        OMSWMSDbContext ctxt,
                        IRepositoryService<BuildingBlocks.Domain.Entities.StockTicket> stockTicketRepository,
                        IRepositoryService<StockTicketType> stockTicketTypeRepository,
                        IRepositoryService<StockTicketStatusChange> stockTicketStatusChangeRepository,
                        IRepositoryService<StockTicketStatus> stockTicketStatusRepository)
    {
        this.context = ctxt;
        this._stockTicketRepository = stockTicketRepository;
        _stockTicketTypeRepository = stockTicketTypeRepository;
        _stockTicketStatusChangeRepository = stockTicketStatusChangeRepository;
        _stockTicketStatusRepository = stockTicketStatusRepository;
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
        model.StockTicketStatusId = (int)StockTicketStatusEnum.New;
        var instance = await this.context.StockTickets.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance == null)
        {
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

        return predicate;
    }

    public async Task<List<StockTicketType>> GetAllStockTicketTypesAsync(CancellationToken token = default)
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

        await context.StockTickets.AddAsync(stockTicket);
        await context.SaveChangesAsync();

        return stockTicket;
    }

    public async Task<int> UpdateStockTicket(BuildingBlocks.Domain.Entities.StockTicket stockTicket)
    {
        if (stockTicket == null)
            throw new ArgumentNullException(nameof(stockTicket));

        await _stockTicketRepository.UpdateAsync(stockTicket);

        return await context.SaveChangesAsync() ;
    }

    public async Task<StockTicketItem> CreateStockTicketItem(StockTicketItem stockTicketItem)
    {
        if (stockTicketItem == null)
            throw new ArgumentNullException(nameof(stockTicketItem));

        stockTicketItem.Id = Guid.NewGuid();
        stockTicketItem.IsActive = true;

        await context.StockTicketItems.AddAsync(stockTicketItem);
        await context.SaveChangesAsync();

        return stockTicketItem;
    }
}
