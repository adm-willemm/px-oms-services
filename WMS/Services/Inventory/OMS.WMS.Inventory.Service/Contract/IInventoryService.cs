using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Contract;
using BuildingBlocks.Domain.Entities;
public interface IInventoryService
{
    Task<SpResponse> CreateInventoryAsync(Inventory inventory);
    Task<SpResponse> UpdateInventoryAsync(Inventory inventory);
    Task<IEnumerable<Inventory>> GetInventoryByFilterAsync(InventoryFiltersInputModel filters);
    Task<Inventory?> GetInventoryAsync(Guid inventoryId); 
    Task<SpResponse> DeleteInventoryAsync(Inventory inventory);
    Task<Inventory?> GetInventoryByIdAsync(Guid inventoryId);
    Task<List<Inventory?>> GetInventoriesByWarehouseId(Guid WarehouseId);
    Task<SpResponse> UpdateInventoryStatusAsync(Inventory inventory);

}