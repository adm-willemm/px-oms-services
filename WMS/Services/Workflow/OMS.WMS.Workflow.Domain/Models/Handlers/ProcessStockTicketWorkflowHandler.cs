
using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class ProcessStockTicketWorkflowHandler : MediatR.IRequestHandler<Commands.ProcessStockTicketWorkflowCommand, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.IStockTicketWorkflowService _stockTicketWorkflowService;
    private readonly Approval.Domain.Services.IApprovalService _approvalService;
    public ProcessStockTicketWorkflowHandler(
                        Services.IStockTicketWorkflowService stwfsvc,
                        Approval.Domain.Services.IApprovalService apprsvvc)
    {
        _stockTicketWorkflowService = stwfsvc;
        _approvalService = apprsvvc;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Commands.ProcessStockTicketWorkflowCommand cmd, CancellationToken token)
    {
        var result = await _stockTicketWorkflowService.TryProcessWorkflow(cmd, token);
        if (result.success)
        {
            if (await _approvalService.SubmitStockTicket(cmd.request.Id, token))
            {
                return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(
                                                                true,
                                                                message: $"Workflow on stock-ticket id: {cmd.request.Id}, was successful and an approval was requested!");
            }

            return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(
                                                                true,
                                                                message: $"Workflow on stock-ticket id: {cmd.request.Id}, was successful!");
        }

        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(false);
    }
}