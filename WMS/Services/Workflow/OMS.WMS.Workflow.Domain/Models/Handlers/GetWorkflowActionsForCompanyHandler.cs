
namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetWorkflowActionsForCompanyHandler : MediatR.IRequestHandler<Queries.GetWorkflowActionsForCompanyQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.ICompanyWorkflowService _companyWorkflowService;
    public GetWorkflowActionsForCompanyHandler(Services.ICompanyWorkflowService compWfSvc)
    {
        _companyWorkflowService = compWfSvc;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Queries.GetWorkflowActionsForCompanyQuery query, CancellationToken cancellationToken)
    {
        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomExistsResponse(await _companyWorkflowService.GetWorkflowActions(query.cid));
    }
}
