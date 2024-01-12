using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Contract;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using OMS.WMS.Inventory.Service.Models;

public interface IInventoryService
{
    Task<SpResponse> CreateInventoryAsync(Inventory inventory);
    Task<SpResponse> UpdateInventoryAsync(Inventory inventory);
    Task<PageData<Inventory>> GetInventoriesByFilterAsync(PaginationModel Pagination, Data.Filters.InventoryFilter filter, CancellationToken token = default); 
    Task<Inventory?> GetInventoryAsync(Guid inventoryId); 
    Task<SpResponse> DeleteInventoryAsync(Inventory inventory);
    Task<Inventory?> GetInventoryByIdAsync(Guid inventoryId);
    Task<List<Inventory>> GetInventoriesByWarehouseId(Guid warehouseId);
    Task<SpResponse> UpdateInventoryStatusAsync(Inventory inventory);
    Task<Inventory?> GetOneInventoryAsync(Guid inventoryId);
}