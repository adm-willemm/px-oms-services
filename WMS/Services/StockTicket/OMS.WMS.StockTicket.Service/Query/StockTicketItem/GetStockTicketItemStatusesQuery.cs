using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.StockTicket.Service.Query.StockTicketItem
{
    public record GetStockTicketItemStatusesQuery() : IRequest<OMSResponse> { }
}