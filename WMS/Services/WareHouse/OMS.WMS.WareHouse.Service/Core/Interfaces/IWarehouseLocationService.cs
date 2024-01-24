using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Core.Interfaces;

public interface IWarehouseLocationService
{
    Task<PageData<WarehouseLocation>> GetAllWareHouseLocations(PaginationModel paginationModel);

    Task<PageData<WarehouseLocation>> GetAllWareHouseLocations(PaginationModel paginationModel, GetWarehouseLocationsFilter filter);
    Task<PageData<WarehouseLocation>> GetWarehouseLocationByWarehouseId(PaginationModel paginationModel, Guid warehouseId);
    Task<WarehouseLocation> GetWareHouseLocationById(Guid id);
    Task<WarehouseLocation> GetWareHouseLocation(Guid id, Guid wareHouseId);
    Task<WarehouseLocation> CreateWareHouseLocation(WarehouseLocation warehouseLocation);
    Task<bool> UpdateWareHouseLocation(WarehouseLocation warehouseLocation);
    Task<WarehouseLocation> GetWarehouseLocationByStore(Guid warehouseId, string store);
    Task<WarehouseLocation> GetWarehouseLocationByBinNumber(Guid warehouseId, string binNumber);
}