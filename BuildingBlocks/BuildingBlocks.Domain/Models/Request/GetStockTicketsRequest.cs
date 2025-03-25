using BuildingBlocks.Domain.Filters;

namespace BuildingBlocks.Domain.Models.Request;

public class GetStockTicketsRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetStockTicketsFilter Filter { get; set; } = new Filters.GetStockTicketsFilter();
}
