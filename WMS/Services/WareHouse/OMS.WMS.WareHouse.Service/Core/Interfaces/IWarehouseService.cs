namespace OMS.WMS.WareHouse.Service.Core.Interfaces;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

public interface IWarehouseService
{
    Task<PageData<Warehouse>> GetAllWarehouses(PaginationModel paginationModel, GetWarehousesFilter getWarehousesFilter);
    Task<PageData<Warehouse>> GetWarehousesByCompanyId(PaginationModel paginationModel, Guid companyId);
    Task<bool> UpdateWarehouse(Warehouse warehouse);
    Task<Warehouse> GetWarehouse(Guid id, Guid companyId);
    Task<Warehouse> GetWarehouseById(Guid id);
    Task<Warehouse> GetWarehouseByGps(string gpsLocation, Guid companyId);
    Task<Warehouse> CreateWarehouse(Warehouse warehouse);
    Task<MobileWarehouse> CreateMobileWarehouse(MobileWarehouse warehouse);
    Task<MobileWarehouse> GetMobileWarehouse(Guid warehouseId, string registrationNo);
    Task<bool> UpdateMobileWarehouse(MobileWarehouse warehouse);
}