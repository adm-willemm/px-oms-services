using BuildingBlocks.Domain.Filters;

namespace OMS.WMS.StockTicket.Api.Request;

public class GetStockTicketsRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public BuildingBlocks.Domain.Filters.GetStockTicketsFilter Filter { get; set; } = new BuildingBlocks.Domain.Filters.GetStockTicketsFilter();
}
