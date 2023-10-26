
namespace OMS.WMS.Company.Service.Query.Company;

public record ExportCompanyCsvQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.GetCompaniesFilter filter) : IRequest<ReportResponse>;