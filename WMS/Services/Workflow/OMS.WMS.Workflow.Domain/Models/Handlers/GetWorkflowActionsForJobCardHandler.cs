
namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetWorkflowActionsForJobCardHandler : MediatR.IRequestHandler<Queries.GetWorkflowActionsForJobCardQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.IJobCardWorkflowService _jobCardWorkflowService;
    public GetWorkflowActionsForJobCardHandler(Services.IJobCardWorkflowService jcWfSvc)
    {
        _jobCardWorkflowService = jcWfSvc;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Queries.GetWorkflowActionsForJobCardQuery query, CancellationToken cancellationToken)
    {
        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomExistsResponse(await _jobCardWorkflowService.GetWorkflowActions(query.cid));
    }
}