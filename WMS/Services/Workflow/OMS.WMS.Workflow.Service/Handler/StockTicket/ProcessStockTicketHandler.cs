using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.Workflow.Service.Handler.StockTicket;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Workflow.Service.Command.StockTicket;
using OMS.WMS.Workflow.Service.Core.Interfaces;
using System.Net.Sockets;

public class ProcessStockTicketHandler : IRequestHandler<ProcessStockTicketCommand, OMSResponse>
{
    private readonly IWorkflowService _workflowService;
    public ProcessStockTicketHandler(IWorkflowService workflowService)
    {
        _workflowService = workflowService;
    }

    public async Task<OMSResponse> Handle(ProcessStockTicketCommand command, CancellationToken cancellationToken)
    {
        var statusChange = new StockTicketStatusChange
        {
            IsActive = true,
            StockTicketId = command.model.Id,
            StockTicketStatusId = command.toStatusId,
            SortId = 1,
            Created = command.model.Created,
            CreatedBy = command.model.CreatedBy,
            IsDeleted = false
        };

        _ = await _workflowService.AddStockTicketStatusChangeAsync(statusChange);

        //var instance = await _workflowService.CreateCompany(command.model.Adapt<Company>());
        //if (instance != null)
        //    return OMSResponse.SuccessResponse(instance.Adapt<CompanyDto>());
            
        return OMSResponse.CustomResponse(false);
    }
}