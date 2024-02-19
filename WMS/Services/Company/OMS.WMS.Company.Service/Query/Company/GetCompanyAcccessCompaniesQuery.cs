
namespace OMS.WMS.Company.Service.Query.Company;

public record GetCompanyAcccessCompaniesQuery(Guid CurrentUserId) : IRequest<OMSResponse> { }

