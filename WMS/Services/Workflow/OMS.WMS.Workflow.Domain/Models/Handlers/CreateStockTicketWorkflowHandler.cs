using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using MediatR;
using OMS.WMS.Workflow.Service.Command.StockTicketWorkflow;
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Workflow.Domain.Services;
using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.Workflow.Service.Handler.StockTicketWorkflow;

public class CreateStockTicketWorkflowHandler : IRequestHandler<CreateStockTicketWorkflowCommand, OMSResponse>
{
    private readonly IStockTicketWorkflowService _stockTicketWorkflowService;
    public CreateStockTicketWorkflowHandler(IStockTicketWorkflowService stockTicketWorkflowService)
    {
        _stockTicketWorkflowService = stockTicketWorkflowService;
    }

    public async Task<OMSResponse> Handle(CreateStockTicketWorkflowCommand command, CancellationToken cancellationToken)
    {
        //var exist = await _businessHourService.GetCompanyBusinessHourByCompanyIdAndBusinessDayId(command.model.CompanyId, command.model.BusinessDayId);
        //if (exist != null)
            //return OMSResponse.CustomResponse(false, exist, "Company Business Hour already exists!");

        command.model.IsActive = true;

        var instance = await _stockTicketWorkflowService.AddStockTicketWorkflow(command.model.Adapt<BuildingBlocks.Domain.Entities.StockTicketWorkflow>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}