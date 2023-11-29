
namespace OMS.WMS.Company.Service.Handler.BankDetail;

using Mapster;

using BuildingBlocks.Infrastructure.Report;
using OMS.WMS.Company.Service.Query.BankDetail;

public class ExportBankCsvHandler : IRequestHandler<ExportBankCsvQuery, ReportResponse>
{
    private readonly ICompanyService _companyService;
    private readonly IReportManager _reportManager;

    public ExportBankCsvHandler(ICompanyService companyService, IReportManager reportManager)
    {
        _companyService = companyService;
        _reportManager = reportManager;
    }

    public async Task<ReportResponse> Handle(ExportBankCsvQuery query, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetAllBanks(query.pagination, query.filter);
        var data = result.EntityData?.Adapt<List<BuildingBlocks.Domain.Models.BankDto>>();

        return await _reportManager.GenerateCsvReportAsync(new BuildingBlocks.Domain.Models.Request.ReportRequest { ReportData = data.Cast<object>().ToList() });
    }
}