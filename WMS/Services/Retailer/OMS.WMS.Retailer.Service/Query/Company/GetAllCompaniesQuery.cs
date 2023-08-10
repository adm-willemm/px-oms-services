using OMS.WMS.Retailer.Data.Requests.Companies;

namespace OMS.WMS.Retailer.Service.Query.Company;

public record GetAllCompaniesQuery(int Page, int PageSize, GetCompanyFilter Filter = null) : IRequest<OMSResponse> { }