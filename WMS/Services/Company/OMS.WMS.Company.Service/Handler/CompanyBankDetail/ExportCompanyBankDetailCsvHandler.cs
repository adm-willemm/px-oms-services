
namespace OMS.WMS.Company.Service.Handler.BankDetail;

using Mapster;

using BuildingBlocks.Infrastructure.Report;
using OMS.WMS.Company.Service.Query.BankDetail;

public class ExportCompanyBankDetailCsvHandler : IRequestHandler<ExportCompanyBankDetailCsvQuery, ReportResponse>
{
    private readonly ICompanyService _companyService;
    private readonly IReportManager _reportManager;

    public ExportCompanyBankDetailCsvHandler(ICompanyService companyService, IReportManager reportManager)
    {
        _companyService = companyService;
        _reportManager = reportManager;
    }

    public async Task<ReportResponse> Handle(ExportCompanyBankDetailCsvQuery query, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetAllCompanyBanksDetails(query.pagination, query.filter);
        var data = result.EntityData?.Adapt<List<BuildingBlocks.Domain.Models.CompanyBankDetailDto>>();

        return await _reportManager.GenerateCsvReportAsync(new BuildingBlocks.Domain.Models.Request.ReportRequest { ReportData = data.Cast<object>().ToList() });
    }
}