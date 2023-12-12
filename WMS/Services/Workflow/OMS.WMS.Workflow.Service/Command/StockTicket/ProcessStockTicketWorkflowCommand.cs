
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Workflow.Service.Command.StockTicket;

public record ProcessStockTicketWorkflowCommand(BuildingBlocks.Domain.Models.StockTicketDto model, string stockTicketWorkflowActionCode, int toStatusId) : IRequest<OMSResponse> { }