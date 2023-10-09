using OMS.WMS.Company.Data.Requests.Companies;

namespace OMS.WMS.Company.Service.Query.Company;

public record ExportCompanyCsvQuery(int Page, int PageSize, GetCompanyFilter GetCompanyFilter) : IRequest<ReportResponse>;