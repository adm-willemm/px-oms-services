
namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class GetCurrentWorkflowStepHandler : MediatR.IRequestHandler<Queries.GetCurrentWorkflowStepQuery, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.IStockTicketWorkflowService _stockTicketWorkflowService;
    public GetCurrentWorkflowStepHandler(Services.IStockTicketWorkflowService stwfsvc)
    {
        _stockTicketWorkflowService = stwfsvc;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Queries.GetCurrentWorkflowStepQuery query, CancellationToken cancellationToken)
    {
        //  get stock-ticket being processed & the workflow step (action-id) being executed!
        var result = await _stockTicketWorkflowService.GetCurrentWorkflowStep(query.stid);
        if (result != null)
            return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(true, result);

        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(false);
    }
}
