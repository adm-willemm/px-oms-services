namespace OMS.WMS.Warehouse.Data.Requests.Warehouses;

public static class WarehouseExtensions
{
    public static BuildingBlocks.Domain.Entities.Warehouse ToWarehouseDb(this CreateWarehouseRequest request, Guid companyId)
    => new()
    {
        AllowBinLocations = request.AllowBinLocations,
        AllowBuyInto = request.AllowBuyInto,
        AllowNegativeStock = request.AllowNegativeStock,
        AllowSellFrom = request.AllowSellFrom,
        CanDispatch = request.CanDispatch,
        CanReceive = request.CanReceive,
        CanReceivePR = request.CanReceivePR,
        Code = request.Code,
        CompanyId = companyId,
        GPSLocation = request.GPSLocation,
        Description = request.Description,
        Notes = request.Notes,
        RegionId = request.RegionId,
        SageEvoTypeId = request.SageEvoTypeId,
        WarehouseTypeId = request.WarehouseTypeId,
        ParentWarehouseId = request.ParentWarehouseId
    };
}