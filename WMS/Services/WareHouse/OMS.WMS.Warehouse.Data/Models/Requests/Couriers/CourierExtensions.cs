namespace OMS.WMS.Warehouse.Data.Models.Requests.Couriers;

public static class CourierExtensions
{
    public static BuildingBlocks.Domain.Entities.Courier ToCourierDb(this CreateCourierRequest request, Guid companyId)
   => new()
   {
       CompanyId = companyId,
       HasSLA = request.HasSla
   };
}
