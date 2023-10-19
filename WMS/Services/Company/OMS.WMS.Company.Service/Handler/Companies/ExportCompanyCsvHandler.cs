
namespace OMS.WMS.Company.Service.Handler.Companies;

using Mapster;

using BuildingBlocks.Infrastructure.Report;

public class ExportCompanyCsvHandler : IRequestHandler<Query.Company.ExportCompanyCsvQuery, ReportResponse>
{
    private readonly ICompanyService _companyService;
    private readonly IReportManager _reportManager;

    public ExportCompanyCsvHandler(ICompanyService companyService, IReportManager reportManager)
    {
        _companyService = companyService;
        _reportManager = reportManager;
    }

    public async Task<ReportResponse> Handle(Query.Company.ExportCompanyCsvQuery query, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetAllCompanies(query.Page, query.PageSize, query.GetCompanyFilter);
        var data = result.Item1?.Adapt<List<BuildingBlocks.Domain.Models.CompanyDto>>();

        return await _reportManager.GenerateCsvReportAsync(new BuildingBlocks.Domain.Models.Request.ReportRequest { ReportData = data.Cast<object>().ToList() });       
    }
}