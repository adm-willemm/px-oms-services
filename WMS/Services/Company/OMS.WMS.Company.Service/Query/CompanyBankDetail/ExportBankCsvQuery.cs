
namespace OMS.WMS.Company.Service.Query.BankDetail;

public record ExportBankCsvQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.GetBanksFilter filter) : IRequest<ReportResponse>;