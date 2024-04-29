using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Workflow.Domain.Models.Queries;
using OMS.WMS.Workflow.Domain.Services;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetStockTicketWorkflowsHandler : IRequestHandler<GetStockTicketWorkflowsQuery, OMSResponse>
{
    private readonly IStockTicketWorkflowService _stockTicketWorkflowService;

    public GetStockTicketWorkflowsHandler(IStockTicketWorkflowService stwfsvc)
    {
        _stockTicketWorkflowService = stwfsvc;
    }

    public async Task<OMSResponse> Handle(GetStockTicketWorkflowsQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _stockTicketWorkflowService.GetStockTicketWorkflows());
    }
}