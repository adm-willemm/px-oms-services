using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Workflow.Domain.Models.Queries;
using OMS.WMS.Workflow.Domain.Services;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetWorkflowsHandler : IRequestHandler<GetWorkflowsQuery, OMSResponse>
{
    private readonly IWorkflowsTypeService _workflowsTypeService;

    public GetWorkflowsHandler(IWorkflowsTypeService workflowsTypeService)
    {
        _workflowsTypeService = workflowsTypeService;
    }

    public async Task<OMSResponse> Handle(GetWorkflowsQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _workflowsTypeService.GetWorkflows());
    }
}