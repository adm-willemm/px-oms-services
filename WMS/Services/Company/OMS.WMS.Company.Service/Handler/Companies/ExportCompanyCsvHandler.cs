using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using BuildingBlocks.Infrastructure.Report;
using Mapster;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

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
       return await _reportManager.GenerateCsvReportAsync(new BuildingBlocks.Domain.Models.Request.ReportRequest { ReportData = JsonConverterExtension.ReformedJson(result.Item1).Adapt<List<CompanyDto>>().Cast<object>().ToList() });       
    }
}