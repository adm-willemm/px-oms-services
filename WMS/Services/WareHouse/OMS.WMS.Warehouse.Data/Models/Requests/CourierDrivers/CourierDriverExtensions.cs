using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.Warehouse.Data.Models.Requests.CourierDrivers;

public static class CourierDriverExtensions
{
    public static CourierDriver ToCourierDriverDb(this CreateCourierDriverRequest request)
    => new()
    {
        CellNumber = request.CellNumber,
        CourierId = request.CourierId,
        HasFlags = request.HasFlags,
        IdCardScan = request.IdCardScan,
        VehicleLicenseScan = request.VehicleLicenseScan,
        PersonId = request.PersonId
    };
}