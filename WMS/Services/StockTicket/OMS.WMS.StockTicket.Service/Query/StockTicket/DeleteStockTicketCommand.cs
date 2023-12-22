using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.StockTicket.Service.Query.StockTicket
{
    public record DeleteStockTicketCommand(Guid stockTicketId) : IRequest<OMSResponse> { }
}