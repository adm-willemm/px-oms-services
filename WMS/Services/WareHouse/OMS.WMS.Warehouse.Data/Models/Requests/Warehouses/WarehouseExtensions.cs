using BuildingBlocks.Domain.Entities;
using OMS.WMS.Warehouse.Data.Models.Requests.MobileWarehouse;

namespace OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;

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

    public static MobileWarehouse ToMobileWarehouseDb(this CreateMobileWarehouseRequest request, Guid warehouseId)
    => new()
    {
        VehicelTypeId = request.VehicleTypeId,
        WarehouseId = warehouseId,
        MakeModel = request.MakeModel,
        PersonId = request.PersonId,
        RegistrationNo = request.RegistrationNo
    };
}