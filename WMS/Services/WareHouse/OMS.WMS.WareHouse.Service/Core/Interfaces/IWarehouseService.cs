using OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;
using BuildingBlocks.Domain.Entities;

public interface IWarehouseService
{
    Task<Tuple<List<Warehouse>, int>> GetAllWarehouses(int page, int pageSize, WarehouseFilters warehouseFilters);
    Task<IEnumerable<Warehouse>> GetWarehousesByCompanyId(int page, int pageSize, Guid companyId);
    Task<bool> UpdateWarehouse(Warehouse warehouse);
    Task<Warehouse> GetWarehouse(Guid id, Guid companyId);
    Task<Warehouse> GetWarehouseById(Guid id);
    Task<Warehouse> GetWarehouseByGps(string gpsLocation, Guid companyId);
    Task<Warehouse> CreateWarehouse(Warehouse warehouse);
    Task<MobileWarehouse> CreateMobileWarehouse(MobileWarehouse warehouse);
    Task<MobileWarehouse> GetMobileWarehouse(Guid warehouseId, string registrationNo);
    Task<bool> UpdateMobileWarehouse(MobileWarehouse warehouse);
}