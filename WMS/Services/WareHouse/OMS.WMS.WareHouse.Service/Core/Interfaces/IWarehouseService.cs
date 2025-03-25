
using BuildingBlocks.Domain.Filters;
using Entities = BuildingBlocks.Domain.Entities;
using Models = BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface IWarehouseService
{
    Task<PageData<Entities.Warehouse>> GetAllWarehouses(Models.PaginationModel paginationModel, GetWarehousesFilter getWarehousesFilter);
    Task<PageData<Entities.Warehouse>> GetWarehousesByCompanyId(Models.PaginationModel paginationModel, Guid companyId);
    Task<bool> UpdateWarehouse(Entities.Warehouse warehouse);
    Task<Entities.Warehouse> GetWarehouse(Guid id, Guid companyId);
    Task<Entities.Warehouse> GetWarehouseById(Guid id);
    Task<Entities.Warehouse> GetWarehouseByGps(string gpsLocation, Guid companyId);

    Task<Entities.Warehouse> GetWarehouseByGps(string gpsLocation);
    Task<Entities.Warehouse> CreateWarehouse(Entities.Warehouse warehouse);

    Task<List<Entities.Warehouse>> GetChildWarehousesByParentId(Guid parentId);

    Task<Entities.Warehouse> GetParentWarehouseByChildId(Guid childId);
}