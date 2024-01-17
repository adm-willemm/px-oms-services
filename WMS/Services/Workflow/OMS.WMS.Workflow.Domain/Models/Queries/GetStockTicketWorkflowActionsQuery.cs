using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Workflow.Domain.Models.Queries;

public record GetStockTicketWorkflowActionsQuery(Guid stockTicketId) : IRequest<OMSResponse> { }