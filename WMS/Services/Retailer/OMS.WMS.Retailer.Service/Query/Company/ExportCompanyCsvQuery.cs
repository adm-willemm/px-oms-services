using OMS.WMS.Retailer.Data.Requests.Companies;

namespace OMS.WMS.Retailer.Service.Query.Company;

public record ExportCompanyCsvQuery(GetCompanyFilter GetCompanyFilter) : IRequest<ReportResponse>;