
using OMS.WMS.Inventory.Data.Filters;

namespace OMS.WMS.Inventory.Service.Models;

public class GetInventoryRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Data.Filters.InventoryFilter Filter { get; set; } = new Data.Filters.InventoryFilter();
}
