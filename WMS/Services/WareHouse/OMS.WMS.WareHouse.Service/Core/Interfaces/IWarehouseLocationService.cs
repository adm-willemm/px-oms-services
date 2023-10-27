using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface IWarehouseLocationService
{
    Task<IEnumerable<WarehouseLocation>> GetAllWareHouseLocations(int page, int pageSize);
    Task<IEnumerable<WarehouseLocation>> GetWarehouseLocationByWarehouseId(Guid warehouseId, int page, int pageSize);
    Task<WarehouseLocation> GetWareHouseLocationById(Guid id);
    Task<WarehouseLocation> GetWareHouseLocation(Guid id, Guid wareHouseId);
    Task<WarehouseLocation> CreateWareHouseLocation(WarehouseLocation warehouseLocation);
    Task<bool> UpdateWareHouseLocation(WarehouseLocation warehouseLocation);
    Task<WarehouseLocation> GetWarehouseLocationByStore(Guid warehouseId, string store);
    Task<WarehouseLocation> GetWarehouseLocationByBinNumber(Guid warehouseId, string binNumber);
}