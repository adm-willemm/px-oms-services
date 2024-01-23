using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Workflow.Domain.Models.Queries;
using OMS.WMS.Workflow.Domain.Services;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetStockTicketWorkflowActionsHandler : IRequestHandler<GetStockTicketWorkflowActionsQuery, OMSResponse>
{
    private readonly IStockTicketWorkflowService _stockTicketWorkflowService;

    public GetStockTicketWorkflowActionsHandler(IStockTicketWorkflowService stwfsvc)
    {
        _stockTicketWorkflowService = stwfsvc;
    }

    public async Task<OMSResponse> Handle(GetStockTicketWorkflowActionsQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _stockTicketWorkflowService.GetWorkflowActions());
    }
}