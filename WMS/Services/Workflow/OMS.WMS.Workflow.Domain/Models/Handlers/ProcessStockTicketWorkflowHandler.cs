
using Azure.Core;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Workflow.Domain.Models.Commands;
using OMS.WMS.Workflow.Domain.Models.Requests;
using System.Runtime.Intrinsics.Arm;
using System.Text.Json;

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

    public async Task<OMSResponse> Handle(ProcessStockTicketWorkflowCommand cmd, CancellationToken token)
    {
        //  get stock-ticket being processed & the workflow step (action-id) being executed!
        var stockTicket = await _stockTicketWorkflowService.GetStockTicket(cmd.request.Id);
        if (stockTicket == null)
            return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(false);

        var requestedAction = await _stockTicketWorkflowService.GetCurrentWorkflowActionForStockTicket(cmd.request.Id, cmd.request.ActionId, token);
        if (requestedAction == null)
            return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(false);

        //  first process an approval...
        if (requestedAction.RequireApproval)
        {
            await _approvalService.SubmitStockTicket(cmd.request.Id, cmd.request.UserId, token);
        }
        else
        {
            //  process stock-tickets as they come....
            switch (requestedAction.StockTicketWorkflowAction?.Code)
            {
                case "DISP":
                    {
                        switch (stockTicket.StockTicketType.Code)
                        {
                            case "TO":
                                break;

                            default:
                                break;
                        }
                        //  NB! we doing a dispatch workflow action!
                        DispatchActionModel model = JsonSerializer.Deserialize<DispatchActionModel>(cmd.request.ActionModel.Value.GetRawText());

                        //    //= (DispatchActionModel)cmd.request.ActionModel;
                        //switch (request.WorkflowItem.ActionId)
                        //{ 
                        //    case 3: // Assuming '3' signifies a DispatchActionModel
                        //        specificActionModel 
                        //            = JsonSerializer.Deserialize<DispatchActionModel>(request.ActionModel.GetRawText());
                        //        break;
                        //        // Handle other ActionId cases as necessary
                        //} 
                        //  
                        //  ToWarehouseId is available here!
                    }
                    break;

                default:
                    break;
            }


            var result = await _stockTicketWorkflowService.TryProcessWorkflow(cmd, token);
            if (result.success)
            {
                if (await _approvalService.SubmitStockTicket(cmd.request.Id, cmd.request.UserId, token))
                {
                    return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(
                                                                    true,
                                                                    message: $"Workflow on stock-ticket id: {cmd.request.Id}, was successful and an approval was requested!");
                }

                return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(
                                                                    true,
                                                                    message: $"Workflow on stock-ticket id: {cmd.request.Id}, was successful!");
            }
        }

        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(false);
    }

    //public async Task<OMSResponse> Handle(ProcessStockTicketWorkflowCommand<WorkflowActionModel> cmd, CancellationToken cancellationToken)
    //{
    //}

    //public async Task<OMSResponse> Handle(ProcessStockTicketWorkflowCommand<DispatchActionModel> cmd, CancellationToken token)
    //{
    //}

    //public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Commands.ProcessStockTicketWorkflowCommand cmd, CancellationToken token)
    //{
    //}
}