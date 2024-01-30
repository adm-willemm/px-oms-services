namespace OMS.WMS.Company.Service.Query.Retailer;

public record GetRetailerTerminalTellerCountByCompanyIdQuery(Guid CompanyId) : IRequest<OMSResponse> { }