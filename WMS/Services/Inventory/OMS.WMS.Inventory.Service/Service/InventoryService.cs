using BuildingBlocks.Domain.Enums;
using OMS.WMS.Inventory.Service.Models.Input;
using System.Linq.Expressions;

namespace OMS.WMS.Inventory.Service.Service;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Inventory.Data.Filters;
using OMS.WMS.Inventory.Service.Models;
using System;
using System.Collections.Generic;

public class InventoryService : IInventoryService
{
    private readonly IRepositoryService<Inventory> _inventoryRepository;
    public InventoryService(
        IRepositoryService<Inventory> inventoryRepository
        )
    {
        _inventoryRepository = inventoryRepository;
    }

    public async Task<SpResponse> CreateInventoryAsync(Inventory inventory)
    {
        inventory.Id = Guid.NewGuid();
        inventory.InventoryStatusId = (int)InventoryStatusEnum.Active;
        inventory.Created = DateTimeOffset.Now;
        inventory.CreatedBy = Guid.Empty;
        inventory.Modified = DateTimeOffset.Now;
        inventory.ModifiedBy = Guid.Empty;


        var result = await _inventoryRepository.CreateAsync(inventory);

        return result.GetSpCreateResponse<Inventory>(inventory);
    }

    public async Task<SpResponse> DeleteInventoryAsync(Inventory inventory)
    {
        var result = await _inventoryRepository.UpdateAsync(inventory);
        return result.GetSpDeleteResponse<Inventory>();
    }

    public async Task<Inventory?> GetOneInventoryAsync(Guid inventoryId) 
    {
        var data = await _inventoryRepository.GetOneAsync(x => x.IsActive && !x.IsDeleted && x.Id == inventoryId);
        return data;
    }

    public async Task<Inventory?> GetInventoryByIdAsync(Guid inventoryId)
    {
        var data = await _inventoryRepository.GetSingleAsync(x => x.IsActive && !x.IsDeleted && x.Id == inventoryId, true, includeFunc: query => query.Include(a => a.Product)
                                                                                        .Include(a => a.Warehouse)
                                                                                        .Include(a => a.UOM)
                                                                                        .Include(a => a.InventoryStatus));
        return data;
    }

    public async Task<Inventory?> GetInventoryAsync(Guid inventoryId) 
        => await _inventoryRepository.GetByKeyAsync(
                                        filter: filter => filter.IsActive && filter.Id == inventoryId,
                                        includeFunc: query => query.Include(e => e.Product)
                                                                .Include(e => e.InventoryStatus)
                                                                .Include(e => e.UOM)
                                                                .Include(e => e.Warehouse)
                                                                .Include(e => e.WarehouseLocation));

    public async Task<PageData<Inventory>> GetInventoriesByFilterAsync(PaginationModel Pagination, Data.Filters.InventoryFilter filter, CancellationToken token = default)  
    {
        Expression<Func<Inventory, bool>> query_filter = BuildFilterParams(filter);
        return await _inventoryRepository.GetPagedAsync(
                                Pagination, query_filter,
                                query => query.Include(x => x.Warehouse).Include(x => x.Product),
                                Pagination.SortBy, token);
    }    

    public async Task<SpResponse> UpdateInventoryAsync(Inventory inventory)
    {
        inventory.Modified = DateTimeOffset.Now;
        inventory.ModifiedBy = Guid.Empty;

        var result = await _inventoryRepository.UpdateEntityAsync(inventory);
        return result.GetSpUpdateResponse<Inventory>(inventory);
    }

    public async Task<SpResponse> UpdateInventoryStatusAsync(Inventory inventory)
    {
        var result = await _inventoryRepository.UpdateEntityAsync(inventory);
        return result.GetSpStatusSetResponse<Inventory>(inventory.InventoryStatusId.ToEnumString<InventoryStatusEnum>());
    }

    public async Task<List<Inventory>> GetInventoriesByWarehouseId(Guid warehouseId)
    {
        return await _inventoryRepository.GetAsync(filter: filter => filter.IsActive && filter.WarehouseId == warehouseId);
    }

    private static Expression<Func<Inventory, bool>> BuildFilterParams(Data.Filters.InventoryFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<Inventory, bool>> predicate = e => true;

        if (filter.Id.HasValue && filter.Id != Guid.Empty)
        {
            predicate = predicate.And(e => e.Id == filter.Id);
        }
        if (filter.WarehouseId.HasValue && filter.WarehouseId != Guid.Empty)
        {
            predicate = predicate.And(e => e.WarehouseId == filter.WarehouseId);
        }
        if (!string.IsNullOrEmpty(filter.WarehouseDescription))
        {
            predicate = predicate.And(e => e.Warehouse.Description.Contains(filter.WarehouseDescription));
        }
        if (filter.ProductId.HasValue && filter.ProductId != Guid.Empty)
        {
            predicate = predicate.And(e => e.ProductId == filter.ProductId);
        }
        if (filter.IsDiscontinued.HasValue)
        {
            predicate = predicate.And(e => e.IsDiscontinued == filter.IsDiscontinued);
        }
        if (filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive);
        }
        if (filter.InventoryStatusId != null && filter.InventoryStatusId.Length > 0 && filter.InventoryStatusId.All(e => e != 0))
        {
            predicate = predicate.And(e => filter.InventoryStatusId.Contains(e.InventoryStatusId));
        }
        if (filter.DatePurchased != null && filter.DatePurchased.Length == 2)
        {
            if (filter.DatePurchased[0] < filter.DatePurchased[1])
                predicate = predicate.And(e => e.DatePurchased >= filter.DatePurchased[0] & e.DatePurchased <= filter.DatePurchased[1]);
            else
                predicate = predicate.And(e => e.DatePurchased >= filter.DatePurchased[1] & e.DatePurchased <= filter.DatePurchased[0]);
        }
        if (filter.InvoiceAmount != null && filter.InvoiceAmount.Length == 2 && filter.InvoiceAmount.All(e => e != 0))
        {
            if (filter.InvoiceAmount[0] < filter.InvoiceAmount[1])
                predicate = predicate.And(e => e.InvoiceAmount >= filter.InvoiceAmount[0] & e.InvoiceAmount <= filter.InvoiceAmount[1]);
            else
                predicate = predicate.And(e => e.InvoiceAmount >= filter.InvoiceAmount[1] & e.InvoiceAmount <= filter.InvoiceAmount[0]);
        }
        if (filter.UnitPrice != null && filter.UnitPrice.Length == 2 && filter.UnitPrice.All(e => e != 0))
        {
            if (filter.UnitPrice[0] < filter.UnitPrice[1])
                predicate = predicate.And(e => e.UnitPrice >= filter.UnitPrice[0] & e.UnitPrice <= filter.UnitPrice[1]);
            else
                predicate = predicate.And(e => e.UnitPrice >= filter.UnitPrice[1] & e.UnitPrice <= filter.UnitPrice[0]);
        }
        if (!string.IsNullOrEmpty(filter.SerialNumber))
        {
            predicate = predicate.And(e => e.SerialNumber.Contains(filter.SerialNumber));
        }
        if (!string.IsNullOrEmpty(filter.PONumber))
        {
            predicate = predicate.And(e => e.PONumber.Contains(filter.PONumber));
        }
        if (!string.IsNullOrEmpty(filter.InvoiceNumber))
        {
            predicate = predicate.And(e => e.InvoiceNumber.Contains(filter.InvoiceNumber));
        }
        if (!string.IsNullOrEmpty(filter.Notes))
        {
            predicate = predicate.And(e => e.Notes.Contains(filter.Notes));
        }

        return predicate;
    }
}