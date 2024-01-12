

namespace OMS.WMS.Inventory.Data.Requests;

public class GetInventoryRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.Filters Filter { get; set; } = new Filters.Filters();
}
