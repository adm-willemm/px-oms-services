using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Workflow.Service.Query.StockTicket;

public record GetStockTicketWorkflowActionsQuery(Guid stockTicketId) : IRequest<OMSResponse> { }