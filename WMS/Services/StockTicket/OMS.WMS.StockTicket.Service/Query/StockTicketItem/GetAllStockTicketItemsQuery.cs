using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.StockTicket.Service.Query.StockTicketItem
{
    public record GetAllStockTicketItemsQuery(Guid stockTicketId) : IRequest<OMSResponse> { }
    public record GetAllStockTicketItemsByStockTicketIdQuery(Guid stockTicketId, BuildingBlocks.Domain.Models.PaginationModel pagination, BuildingBlocks.Domain.Filters.GetStockTicketItemsFilter Filter) : IRequest<OMSResponse> { }
}