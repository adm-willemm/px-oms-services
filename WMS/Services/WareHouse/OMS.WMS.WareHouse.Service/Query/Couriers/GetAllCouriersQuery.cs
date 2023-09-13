namespace OMS.WMS.WareHouse.Service.Query.Couriers;

public record GetAllCouriersQuery(int Page, int PageSize) : IRequest<OMSResponse>;