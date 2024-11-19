
namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetWorkflowActionsForCRMCaseHandler : MediatR.IRequestHandler<Queries.GetWorkflowActionsForCRMCaseQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.ICRMCaseWorkflowService _crmCaseWorkflowService;
    public GetWorkflowActionsForCRMCaseHandler(Services.ICRMCaseWorkflowService crmWfSvc)
    {
        _crmCaseWorkflowService = crmWfSvc;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Queries.GetWorkflowActionsForCRMCaseQuery query, CancellationToken cancellationToken)
    {
        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomExistsResponse(await _crmCaseWorkflowService.GetWorkflowActions(query.cid));
    }
}