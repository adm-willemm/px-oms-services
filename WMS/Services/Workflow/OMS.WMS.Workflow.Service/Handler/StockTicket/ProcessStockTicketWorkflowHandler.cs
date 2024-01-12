using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;

namespace OMS.WMS.Workflow.Service.Handler.StockTicket;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using MediatR;
using OMS.WMS.Workflow.Service.Command.StockTicket;
using OMS.WMS.Workflow.Service.Core.Interfaces;
using System.Net.Sockets;

public class ProcessStockTicketWorkflowHandler : IRequestHandler<ProcessStockTicketWorkflowCommand, OMSResponse>
{
    private readonly IWorkflowService _workflowService;
    private readonly IRepositoryService<StockTicket> _stockTicketService;
    private readonly IRepositoryService<StockTicketWorkflow> _stockTicketWorkflowService;
    public ProcessStockTicketWorkflowHandler(IWorkflowService workflowService, IRepositoryService<StockTicket> stockTicketService, IRepositoryService<StockTicketWorkflow> stockTicketWorkflowService)
    {
        _workflowService = workflowService;
        _stockTicketService = stockTicketService;
        _stockTicketWorkflowService = stockTicketWorkflowService;
    }

    public async Task<OMSResponse> Handle(ProcessStockTicketWorkflowCommand command, CancellationToken cancellationToken)
    {

        var resultModel = await _stockTicketService.GetByKeyAsync(c => c.Id == command.stockTicketId);
        if (resultModel == null)
            return OMSResponse.CustomExistsResponse("Could not find a Stock Ticket record to update!");

        var workflow = await _stockTicketWorkflowService.GetOneAsync(filter: e => e.IsActive && e.NoteTypeId == resultModel.StockTicketTypeId && e.FromStatusId == resultModel.StockTicketStatusId && e.StockTicketWorkflowActionId == command.actionId);

        if (workflow != null)
        {
            if (workflow.ToStatusId != null)
            {
                resultModel.StockTicketStatusId = workflow.ToStatusId.Value;
                resultModel.Modified = DateTimeOffset.Now;
                resultModel.ModifiedBy = Guid.Empty;

                if (await _stockTicketService.UpdateAsync(resultModel))
                {
                    var statusChange = new StockTicketStatusChange
                    {
                        IsActive = true,
                        StockTicketId = command.stockTicketId,
                        StockTicketStatusId = workflow.ToStatusId.Value,
                        SortId = 1,
                        Created = DateTimeOffset.Now,
                        CreatedBy = Guid.Empty,
                        IsDeleted = false
                    };

                    _ = await _workflowService.AddStockTicketStatusChangeAsync(statusChange);
                    return OMSResponse.SuccessResponse(resultModel);
                }
            } else
            {
                return OMSResponse.CustomResponse(false, null, "The Stock Ticket - To Status could not be found");
            }
        }
            
        return OMSResponse.CustomResponse(false, null, "A Stock Ticket Workflow could not be found");
    }
}