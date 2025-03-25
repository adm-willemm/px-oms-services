
namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class ProcessStockTicketWorkflowHandler : MediatR.IRequestHandler<Commands.ProcessStockTicketWorkflowCommand, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.IStockTicketWorkflowService _stockTicketWorkflowService;
    public ProcessStockTicketWorkflowHandler(Services.IStockTicketWorkflowService stwfsvc)
    {
        _stockTicketWorkflowService = stwfsvc;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Commands.ProcessStockTicketWorkflowCommand cmd, CancellationToken token)
    {
        //  get stock-ticket being processed & the workflow step (action-id) being executed!
        var result = await _stockTicketWorkflowService.ProcessWorkflow(cmd);
        if (result != null)
            return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(true, result);

        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(false);
    }
}