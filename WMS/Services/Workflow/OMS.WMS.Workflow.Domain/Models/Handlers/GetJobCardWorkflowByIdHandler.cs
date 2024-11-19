
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Workflow.Domain.Services;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetJobCardWorkflowByIdHandler : MediatR.IRequestHandler<Queries.GetJobCardWorkflowByIdQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly IJobCardWorkflowService _jobCardWorkflowService;

    public GetJobCardWorkflowByIdHandler(IJobCardWorkflowService jobCardWorkflowService)
    {
        _jobCardWorkflowService = jobCardWorkflowService;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Queries.GetJobCardWorkflowByIdQuery query, CancellationToken token)
    {
        var JobCardWorkflow = await _jobCardWorkflowService.GetJobCardWorkflowById(query.Id);
        if (JobCardWorkflow != null)
            return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(true, JobCardWorkflow);

        return OMSResponse.CustomResponse(false);
    }
}
