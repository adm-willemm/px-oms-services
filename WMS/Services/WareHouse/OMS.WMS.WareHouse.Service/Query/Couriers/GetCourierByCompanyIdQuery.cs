namespace OMS.WMS.WareHouse.Service.Query.Couriers;

public record GetCourierByCompanyIdQuery(Guid CompanyId) : IRequest<OMSResponse>;