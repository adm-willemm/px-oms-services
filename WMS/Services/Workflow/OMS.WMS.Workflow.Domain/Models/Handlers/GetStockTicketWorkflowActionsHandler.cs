using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Workflow.Domain.Models.Queries;
using OMS.WMS.Workflow.Domain.Services;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetStockTicketWorkflowActionsHandler : IRequestHandler<GetStockTicketWorkflowActionsQuery, OMSResponse>
{
    private readonly IWorkflowService _workflowService;

    public GetStockTicketWorkflowActionsHandler(IWorkflowService workflowService)
    {
        _workflowService = workflowService;
    }

    public async Task<OMSResponse> Handle(GetStockTicketWorkflowActionsQuery query, CancellationToken cancellationToken)
    {
        var data = await _workflowService.GetStockTicketWorkflowActions(query.stockTicketId);
        return OMSResponse.CustomExistsResponse(data);
    }
}