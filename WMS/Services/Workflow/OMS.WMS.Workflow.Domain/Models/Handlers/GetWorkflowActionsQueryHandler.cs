
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;
public class GetWorkflowActionsQueryHandler : MediatR.IRequestHandler<Queries.GetWorkflowActionsQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.ICompanyWorkflowService _companyWorkflowService;
    public GetWorkflowActionsQueryHandler(Services.ICompanyWorkflowService compWfSvc)
    {
        _companyWorkflowService = compWfSvc;
    }
    public async Task<OMSResponse> Handle(Queries.GetWorkflowActionsQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _companyWorkflowService.GetWorkflowActions());
    }
}
