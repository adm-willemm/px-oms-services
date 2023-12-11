
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Workflow.Service.Command.StockTicket;

public record ProcessStockTicketCommand(BuildingBlocks.Domain.Models.StockTicketDto model, int toStatusId) : IRequest<OMSResponse> { }