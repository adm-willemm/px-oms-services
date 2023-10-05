using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.Warehouse.Data.Models.Requests.WarehouseLocations;

public static class WarehouseLocationExtensions
{
    public static WarehouseLocation ToWarehouseLocationDb(this CreateWarehouseLocationRequest request, Guid warehouseId)
    => new()
    {
        Store = request.Store,
        BinNumber = request.BinNumber,
        Code = request.Code,
        Description = request.Description,
        WarehouseId = warehouseId,
    };
}