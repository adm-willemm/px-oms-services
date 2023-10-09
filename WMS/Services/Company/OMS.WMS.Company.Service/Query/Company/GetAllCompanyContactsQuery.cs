namespace OMS.WMS.Company.Service.Query.Company;

public record GetAllCompanyContactsQuery(Guid CompanyId) : IRequest<OMSResponse>;