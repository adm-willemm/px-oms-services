
namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetWorkflowActionsForStockTicketHandler : MediatR.IRequestHandler<Queries.GetWorkflowActionsForStockTicketQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.IStockTicketWorkflowService _stockTicketWorkflowService;
    public GetWorkflowActionsForStockTicketHandler(Services.IStockTicketWorkflowService compWfSvc)
    {
        _stockTicketWorkflowService = compWfSvc;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Queries.GetWorkflowActionsForStockTicketQuery query, CancellationToken cancellationToken)
    {
        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomExistsResponse(await _stockTicketWorkflowService.GetWorkflowActions(query.cid));
    }
}