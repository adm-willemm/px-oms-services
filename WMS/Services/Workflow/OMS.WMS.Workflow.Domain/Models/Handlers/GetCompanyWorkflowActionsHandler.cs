
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;
public class GetCompanyWorkflowActionsHandler : MediatR.IRequestHandler<Queries.GetCompanyWorkflowActionsQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.ICompanyWorkflowService _companyWorkflowService;
    public GetCompanyWorkflowActionsHandler(Services.ICompanyWorkflowService compWfSvc)
    {
        _companyWorkflowService = compWfSvc;
    }
    public async Task<OMSResponse> Handle(Queries.GetCompanyWorkflowActionsQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _companyWorkflowService.GetWorkflowActions());
    }
}
