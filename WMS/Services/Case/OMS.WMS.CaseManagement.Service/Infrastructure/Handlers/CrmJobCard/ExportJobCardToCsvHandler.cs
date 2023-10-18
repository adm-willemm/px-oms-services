using BuildingBlocks.Domain.Models.Request;
using BuildingBlocks.Infrastructure.Report;
using OMS.WMS.JobCardManagement.Service.Infrastructure.Queries.CrmJobCard;

namespace OMS.WMS.JobCardManagement.Service.Infrastructure.Handlers.CrmJobCard;

public class ExportJobCardToCsvHandler : IRequestHandler<GetJobCardsExportFilterQuery, ReportResponse>
{
    private readonly IJobCardService _jobCardService;
    private readonly IReportManager _reportManager;
    public ExportJobCardToCsvHandler(IJobCardService jobCardService, IReportManager reportManager)
    {
        _jobCardService = jobCardService;
        _reportManager = reportManager; 
    }
     
    public async Task<ReportResponse> Handle(GetJobCardsExportFilterQuery query, CancellationToken cancellationToken)
    {
        var result = await _jobCardService.GetJobCardsForExportByFilterAsync(query.JobCardFilterRequest); 
        return await _reportManager.GenerateCsvReportAsync(new ReportRequest { ReportData = result.EntityData.Adapt<IEnumerable<JobCardExportOutputModel>>().Cast<object>().ToList() });
    }
}