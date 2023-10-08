namespace OMS.WMS.Company.Service.Query.Retailer;

public record GetRetailerTerminalsByCompanyIdQuery(Guid CompanyId) : IRequest<OMSResponse>;