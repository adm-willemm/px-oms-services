namespace OMS.WMS.Retailer.Service.Query.Company;

public record GetAllCompanyAddressesByCompanyIdQuery(Guid CompanyId) : IRequest<OMSResponse> { } 