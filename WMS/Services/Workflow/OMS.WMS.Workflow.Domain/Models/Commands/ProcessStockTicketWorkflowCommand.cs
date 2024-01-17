
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Workflow.Domain.Models.Commands;

public record ProcessStockTicketWorkflowCommand(Guid stockTicketId, int actionId) : IRequest<OMSResponse> { }