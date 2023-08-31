namespace OMS.WMS.WareHouse.Service.Query.CourierDrivers;

public record GetCourierDriverByCompanyIdQuery(Guid CompanyId) : IRequest<OMSResponse>;