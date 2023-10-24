using BuildingBlocks.Domain.Models;

namespace OMS.WMS.Company.Service.Query.Company;

public record ExportCompanyCsvQuery(PaginationModel pagination, GetCompaniesFilter filter) : IRequest<ReportResponse>;