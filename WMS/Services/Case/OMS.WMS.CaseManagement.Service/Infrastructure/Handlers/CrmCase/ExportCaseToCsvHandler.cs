using BuildingBlocks.Domain.Models.Request;
using BuildingBlocks.Infrastructure.Report;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class ExportCaseToCsvHandler : IRequestHandler<GetCasesExportFilterQuery, ReportResponse>
{
    private readonly ICrmCaseService _crmCaseService;
    private readonly IReportManager _reportManager;
    public ExportCaseToCsvHandler(ICrmCaseService crmCaseService, IReportManager reportManager)
    {
        _crmCaseService = crmCaseService;
        _reportManager = reportManager; 
    }
     
    public async Task<ReportResponse> Handle(GetCasesExportFilterQuery query, CancellationToken cancellationToken)
    {
        var result = await _crmCaseService.GetCasesForExportByFilterAsync(query.CaseFilterRequest); 
        return await _reportManager.GenerateCsvReportAsync(new ReportRequest { ReportData = result.EntityData.Adapt<IEnumerable<CrmCaseExportOutputModel>>().Cast<object>().ToList() });
    }
}