using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.StockTicket.Service.Query.StockTicketItem
{
    public record GetAllStockTicketItemsQuery(Guid stockTicketId) : IRequest<OMSResponse> { }
}