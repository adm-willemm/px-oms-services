
namespace OMS.WMS.Warehouse.Data.Models.Requests;

public class GetWarehouseLocationsRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public BuildingBlocks.Domain.Filters.GetWarehouseLocationsFilter Filter { get; set; } = new BuildingBlocks.Domain.Filters.GetWarehouseLocationsFilter();
}
