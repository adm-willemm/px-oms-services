
namespace OMS.WMS.Inventory.Service.Models;

public class GetInventoryRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public InventoryFilter Filter { get; set; } = new InventoryFilter();
}
