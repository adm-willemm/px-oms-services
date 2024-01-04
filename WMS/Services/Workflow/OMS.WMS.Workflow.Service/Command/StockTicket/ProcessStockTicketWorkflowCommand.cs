
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Workflow.Service.Command.StockTicket;

public record ProcessStockTicketWorkflowCommand(Guid stockTicketId, int actionId) : IRequest<OMSResponse> { }