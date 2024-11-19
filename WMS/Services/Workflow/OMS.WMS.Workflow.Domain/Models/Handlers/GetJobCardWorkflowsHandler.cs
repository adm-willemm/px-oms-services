using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Workflow.Domain.Models.Queries;
using OMS.WMS.Workflow.Domain.Services;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetJobCardWorkflowsHandler : IRequestHandler<GetJobCardWorkflowsQuery, OMSResponse>
{
    private readonly IJobCardWorkflowService _jobCardWorkflowService;

    public GetJobCardWorkflowsHandler(IJobCardWorkflowService jcfsvc)
    {
        _jobCardWorkflowService = jcfsvc;
    }

    public async Task<OMSResponse> Handle(GetJobCardWorkflowsQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _jobCardWorkflowService.GetJobCardWorkflows());
    }
}