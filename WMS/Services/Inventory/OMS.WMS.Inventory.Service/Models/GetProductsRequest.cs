
using OMS.WMS.Inventory.Service.Models.Filters;
using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Models;

public class GetProductsRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public GetProductsFilter Filter { get; set; } = new GetProductsFilter();
}
