using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Workflow.Domain.Services;
using OMS.WMS.Workflow.Service.Command.StockTicketWorkflow;

namespace OMS.WMS.Workflow.Service.Handler.StockTicketWorkflow;

public class UpdateStockTicketWorkflowHandler : IRequestHandler<UpdateStockTicketWorkflowCommand, OMSResponse>
{
    private readonly IStockTicketWorkflowService _stockTicketWorkflowService;
    public UpdateStockTicketWorkflowHandler(IStockTicketWorkflowService stockTicketWorkflowService)
    {
        _stockTicketWorkflowService = stockTicketWorkflowService;
    }

    public async Task<OMSResponse> Handle(UpdateStockTicketWorkflowCommand command, CancellationToken cancellationToken)
    {
        var stockTicketWorkflow = await _stockTicketWorkflowService.GetStockTicketWorkflowById(command.model.Id);
        if (stockTicketWorkflow == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find stock Ticket Workflow!");

        command.model.Created = stockTicketWorkflow.Created;
        command.model.CreatedBy = stockTicketWorkflow.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _stockTicketWorkflowService.UpdateStockTicketWorkflow(command.model.Adapt<BuildingBlocks.Domain.Entities.StockTicketWorkflow>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}