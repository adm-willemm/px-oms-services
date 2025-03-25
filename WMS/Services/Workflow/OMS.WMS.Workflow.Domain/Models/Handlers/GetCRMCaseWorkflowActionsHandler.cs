using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Workflow.Domain.Models.Queries;
using OMS.WMS.Workflow.Domain.Services;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetCRMCaseWorkflowActionsHandler : IRequestHandler<GetCRMCaseWorkflowActionsQuery, OMSResponse>
{
    private readonly ICRMCaseWorkflowService _crmCaseWorkflowService;

    public GetCRMCaseWorkflowActionsHandler(ICRMCaseWorkflowService crmfsvc)
    {
        _crmCaseWorkflowService = crmfsvc;
    }

    public async Task<OMSResponse> Handle(GetCRMCaseWorkflowActionsQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _crmCaseWorkflowService.GetWorkflowActions());
    }
}