using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.StockTicket.Service.Query
{
    public record GetAllStockTicketsQuery (BuildingBlocks.Domain.Models.PaginationModel pagination, BuildingBlocks.Domain.Filters.GetStockTicketsFilter Filter) : IRequest<OMSResponse>{}
}