using OMS.WMS.Warehouse.Data.Requests.Courier;

namespace OMS.WMS.Warehouse.Data.Requests.Couriers;

public static class CourierExtensions
{
    public static BuildingBlocks.Domain.Entities.Courier ToCourierDb(this CreateCourierRequest request, Guid companyId)
   => new()
   {
       CompanyId = companyId,
       HasSLA = request.HasSLA
   };
}
