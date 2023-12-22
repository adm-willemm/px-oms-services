using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.StockTicket.Service.Query.StockTicketItem
{
    public record UpdateStockTicketItemCommand(StockTicketItemDto stockTicketItem) : IRequest<OMSResponse> { }
}