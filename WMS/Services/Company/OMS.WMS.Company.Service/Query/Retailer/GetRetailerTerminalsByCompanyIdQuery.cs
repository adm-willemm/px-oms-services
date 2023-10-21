namespace OMS.WMS.Company.Service.Query.Retailer;

public record GetRetailerTerminalsByCompanyIdQuery(Guid CompanyId, int Page, int PageSize) : IRequest<OMSResponse>;