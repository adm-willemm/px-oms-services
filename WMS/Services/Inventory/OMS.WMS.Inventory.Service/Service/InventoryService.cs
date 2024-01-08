using BuildingBlocks.Domain.Enums;
using OMS.WMS.Inventory.Service.Models.Input;
using System.Linq.Expressions;

namespace OMS.WMS.Inventory.Service.Service;
using BuildingBlocks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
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
        var result = await _inventoryRepository.CreateAsync(inventory);
        return result.GetSpCreateResponse<Inventory>();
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

    public async Task<PageData<Inventory>> GetInventoriesByFilterAsync(InventoryFiltersInputModel filters)  
    {
        Expression<Func<Inventory, bool>> filter = p => (!p.IsDeleted && p.IsActive);

        if (!string.IsNullOrWhiteSpace(filters.InventoryStatusIds))
        {
            var inventoryStatusIdsArray = filters.InventoryStatusIds.Split(',').Select(int.Parse); 
            filter = filter.And(p => inventoryStatusIdsArray.Contains(p.InventoryStatusId)); 
        }
        if (!string.IsNullOrWhiteSpace(filters.UOMIds)) 
        {
            var categoryIdsArray = filters.UOMIds.Split(',').Select(int.Parse);
            filter = filter.And(p => categoryIdsArray.Contains(p.UOMId));
        }
        if (!string.IsNullOrWhiteSpace(filters.Search))
        { 
            filter = filter.And(p => p.SerialNumber.Contains(filters.Search));
        }

        // Include related entities in the query
        return await _inventoryRepository.GetPagedAsync(
                                pagination: new BuildingBlocks.Domain.Models.PaginationModel { Page = filters.PageNumber, PageSize = filters.PageSize },
                                filter: filter,
                                includeFunc: query => query.Include(e => e.Product)
                                                        .Include(e => e.InventoryStatus)
                                                        .Include(e => e.UOM)
                                                        .Include(e => e.Warehouse)
                                                        .Include(e => e.WarehouseLocation),
                                orderBy: "Created");
    }

    public async Task<SpResponse> UpdateInventoryAsync(Inventory inventory)
    {
        var result = await _inventoryRepository.UpdateEntityAsync(inventory);
        return result.GetSpUpdateResponse<Inventory>();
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
}