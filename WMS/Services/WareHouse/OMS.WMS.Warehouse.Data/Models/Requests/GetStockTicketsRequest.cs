
namespace OMS.WMS.Warehouse.Data.Models.Requests;

public class GetStockTicketsRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public BuildingBlocks.Domain.Filters.GetStockAuditsFilter Filter { get; set; } = new BuildingBlocks.Domain.Filters.GetStockAuditsFilter();
}
