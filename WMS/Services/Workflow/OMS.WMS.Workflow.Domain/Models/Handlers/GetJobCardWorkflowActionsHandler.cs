using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Workflow.Domain.Models.Queries;
using OMS.WMS.Workflow.Domain.Services;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetJobCardWorkflowActionsHandler : IRequestHandler<GetJobCardWorkflowActionsQuery, OMSResponse>
{
    private readonly IJobCardWorkflowService _jobCardWorkflowService;

    public GetJobCardWorkflowActionsHandler(IJobCardWorkflowService jcfsvc)
    {
        _jobCardWorkflowService = jcfsvc;
    }

    public async Task<OMSResponse> Handle(GetJobCardWorkflowActionsQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _jobCardWorkflowService.GetWorkflowActions());
    }
}