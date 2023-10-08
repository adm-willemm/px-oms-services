using OMS.WMS.Company.Data.Requests.Companies;

namespace OMS.WMS.Company.Service.Query.Company;

public record GetAllCompaniesQuery(int Page, int PageSize, GetCompanyFilter Filter = null) : IRequest<OMSResponse> { }