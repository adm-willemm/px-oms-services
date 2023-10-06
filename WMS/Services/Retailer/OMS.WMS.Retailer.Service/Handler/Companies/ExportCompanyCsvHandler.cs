using BuildingBlocks.Infrastructure.Report;
using OMS.WMS.Retailer.Data;
using OMS.WMS.Retailer.Service.Query.Company;

namespace OMS.WMS.Retailer.Service.Handler.Companies;

public class ExportCompanyCsvHandler : IRequestHandler<ExportCompanyCsvQuery, ReportResponse>
{
    private readonly ICompanyService _companyService;
    private readonly IReportManager _reportManager;
    public ExportCompanyCsvHandler(ICompanyService companyService, IReportManager reportManager)
    {
        _companyService = companyService;
        _reportManager = reportManager;
    }

    public async Task<ReportResponse> Handle(ExportCompanyCsvQuery request, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetAllCompanies(request.Page, request.PageSize, request.GetCompanyFilter);
       return await _reportManager.GenerateCsvReportAsync(new BuildingBlocks.Domain.Models.Request.ReportRequest { ReportData = result.Item1.ToCompanyListResponse().Cast<object>().ToList() });       
    }
}