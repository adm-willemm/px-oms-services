
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetWorkflowActionsForCompanyQueryHandler : MediatR.IRequestHandler<Queries.GetWorkflowActionsForCompanyQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.ICompanyWorkflowService _companyWorkflowService;
    public GetWorkflowActionsForCompanyQueryHandler(Services.ICompanyWorkflowService compWfSvc)
    {
        _companyWorkflowService = compWfSvc;
    }

    public async Task<OMSResponse> Handle(Queries.GetWorkflowActionsForCompanyQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _companyWorkflowService.GetWorkflowActionsForCompany(query.cid));
    }
}
