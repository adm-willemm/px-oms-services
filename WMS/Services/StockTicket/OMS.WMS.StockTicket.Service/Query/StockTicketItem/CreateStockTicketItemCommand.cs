using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.StockTicket.Service.Query.StockTicketItem
{
    public record CreateStockTicketItemCommand(StockTicketItemDto stockTicket) : IRequest<OMSResponse> { }
}