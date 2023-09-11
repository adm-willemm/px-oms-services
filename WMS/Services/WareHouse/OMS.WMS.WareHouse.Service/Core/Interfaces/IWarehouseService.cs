using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface IWarehouseService
{
    Task<IEnumerable<BuildingBlocks.Domain.Entities.Warehouse>> GetAllWarehouses(int page, int pageSize);
    Task<IEnumerable<BuildingBlocks.Domain.Entities.Warehouse>> GetWarehousesByCompanyId(int page, int pageSize, Guid companyId);
    Task<bool> UpdateWarehouse(BuildingBlocks.Domain.Entities.Warehouse warehouse);
    Task<BuildingBlocks.Domain.Entities.Warehouse> GetWarehouse(Guid id, Guid companyId);
    Task<BuildingBlocks.Domain.Entities.Warehouse> GetWarehouseById(Guid id);
    Task<BuildingBlocks.Domain.Entities.Warehouse> GetWarehouseByGps(string gpsLocation, Guid companyId);
    Task<BuildingBlocks.Domain.Entities.Warehouse> CreateWarehouse(BuildingBlocks.Domain.Entities.Warehouse warehouse);
    Task<MobileWarehouse> CreateMobileWarehouse(MobileWarehouse warehouse);
    Task<MobileWarehouse> GetMobileWarehouse(Guid warehouseId, string registrationNo);
    Task<bool> UpdateMobileWarehouse(MobileWarehouse warehouse);
}