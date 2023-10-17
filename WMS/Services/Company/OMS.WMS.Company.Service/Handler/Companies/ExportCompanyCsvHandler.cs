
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

    public async Task<ReportResponse> Handle(Query.Company.ExportCompanyCsvQuery request, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetAllCompanies(request.Page, request.PageSize, request.GetCompanyFilter);
        var data = result.Item1?.Adapt<List<Data.Responses.Companies.CompanyProfileResponse>>();

        return await _reportManager.GenerateCsvReportAsync(new BuildingBlocks.Domain.Models.Request.ReportRequest { ReportData = data.Cast<object>().ToList() });       
    }
}