using OMS.WMS.Retailer.Data.Requests.Companies;

namespace OMS.WMS.Retailer.Service.Query.Company;

public record ExportCompanyCsvQuery(int Page, int PageSize, GetCompanyFilter GetCompanyFilter) : IRequest<ReportResponse>;