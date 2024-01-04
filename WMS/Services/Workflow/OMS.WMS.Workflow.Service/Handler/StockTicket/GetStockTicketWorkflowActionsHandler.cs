using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Workflow.Service.Core.Interfaces;
using OMS.WMS.Workflow.Service.Query.StockTicket;

namespace OMS.WMS.Workflow.Service.Handler.StockTicket;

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