using BuildingBlocks.Domain.Entities;
using OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface IWarehouseService
{
    Task<Tuple<List<BuildingBlocks.Domain.Entities.Warehouse>, int>> GetAllWarehouses(int page, int pageSize, WarehouseFilters warehouseFilters);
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