

namespace OMS.WMS.Inventory.Data.Requests;

public class GetInventoryRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.InventoryFilter Filter { get; set; } = new Filters.InventoryFilter();
}
