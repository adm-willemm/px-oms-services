namespace OMS.WMS.Company.Service.Query.Company;

public record GetAllCompanyAddressesByCompanyIdQuery(Guid CompanyId) : IRequest<OMSResponse> { }