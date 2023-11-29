
namespace OMS.WMS.Company.Service.Query.BankDetail;

public record ExportCompanyBankDetailCsvQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.GetCompanyBankDetailsFilter filter) : IRequest<ReportResponse>;