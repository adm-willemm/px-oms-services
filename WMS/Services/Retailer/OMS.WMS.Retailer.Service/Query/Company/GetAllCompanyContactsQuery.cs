namespace OMS.WMS.Retailer.Service.Query.Company;

public record GetAllCompanyContactsQuery(Guid CompanyId) : IRequest<OMSResponse>;