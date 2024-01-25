
namespace OMS.WMS.Warehouse.Data.Models.Requests;

public class GetWarehousesRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public BuildingBlocks.Domain.Filters.GetWarehousesFilter Filter { get; set; } = new BuildingBlocks.Domain.Filters.GetWarehousesFilter();
}
