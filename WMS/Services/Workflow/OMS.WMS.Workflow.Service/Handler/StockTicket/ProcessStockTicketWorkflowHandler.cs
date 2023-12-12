using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.Workflow.Service.Handler.StockTicket;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using MediatR;
using OMS.WMS.Workflow.Service.Command.StockTicket;
using OMS.WMS.Workflow.Service.Core.Interfaces;
using System.Net.Sockets;

public class ProcessStockTicketWorkflowHandler : IRequestHandler<ProcessStockTicketWorkflowCommand, OMSResponse>
{
    private readonly IWorkflowService _workflowService;
    private readonly IRepositoryService<StockTicket> _stockTicketService;
    public ProcessStockTicketWorkflowHandler(IWorkflowService workflowService, IRepositoryService<StockTicket> stockTicketService)
    {
        _workflowService = workflowService;
        _stockTicketService = stockTicketService;
    }

    public async Task<OMSResponse> Handle(ProcessStockTicketWorkflowCommand command, CancellationToken cancellationToken)
    {

        var resultModel = await _stockTicketService.GetByKeyAsync(c => c.Id == command.model.Id);
        if (resultModel == null)
            return OMSResponse.CustomExistsResponse("Could not find a Stock Ticket record to update!");


        resultModel.StockTicketStatusId = command.toStatusId;
        resultModel.Modified = DateTimeOffset.Now;
        resultModel.ModifiedBy = Guid.Empty;

        if (await _stockTicketService.UpdateAsync(resultModel))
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
            return OMSResponse.SuccessResponse(resultModel);
        }
            
        return OMSResponse.CustomResponse(false);
    }
}