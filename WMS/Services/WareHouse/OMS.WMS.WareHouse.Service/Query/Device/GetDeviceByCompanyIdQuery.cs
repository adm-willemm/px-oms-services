namespace OMS.WMS.WareHouse.Service.Query.Device;

public record GetDeviceByCompanyIdQuery(Guid CompanyId) : IRequest<OMSResponse>;