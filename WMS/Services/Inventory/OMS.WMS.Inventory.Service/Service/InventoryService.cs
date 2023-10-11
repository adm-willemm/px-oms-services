using BuildingBlocks.Domain.Enums;
using OMS.WMS.Inventory.Service.Models.Input;
using System.Linq.Expressions;

namespace OMS.WMS.Inventory.Service.Service;
using BuildingBlocks.Domain.Entities;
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

    public async Task<Inventory?> GetInventoryByIdAsync(Guid inventoryId)
    {
        var data = await _inventoryRepository.GetSingleAsync(x => x.IsActive && !x.IsDeleted && x.Id == inventoryId, true);
        return data;
    }

    public async Task<Inventory?> GetInventoryAsync(Guid inventoryId)
    {
        Expression<Func<Inventory, bool>> filter = p => (!p.IsDeleted && p.IsActive && p.Id == inventoryId);

        // Include related entities in the query
        var inventory = await _inventoryRepository.GetByIdAsync(
            filter,
            includeProperties: "Product,InventoryStatus,UOM,Warehouse,WarehouseLocation"
        );
        return inventory;
    }

    public async Task<IEnumerable<Inventory>> GetInventoryByFilterAsync(InventoryFiltersInputModel filters) 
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
        var crmCases = await _inventoryRepository.GetFilteredAndPagedAsync(
            filter,
            filters.PageNumber,
            filters.PageSize,
            includeProperties: "Product,InventoryStatus,UOM,Warehouse,WarehouseLocation",
            "Created"
        );

        return crmCases;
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

    public async Task<List<Inventory?>> GetInventoryByIdWarehouseId(Guid WarehouseId)
    {
        Expression<Func<Inventory, bool>> filter = p => (!p.IsDeleted && p.IsActive && p.WarehouseId == WarehouseId);
        // Include related entities in the query
        List<Inventory> inventory = await _inventoryRepository.GetAllAsync(filter);
        return inventory;
    }
}