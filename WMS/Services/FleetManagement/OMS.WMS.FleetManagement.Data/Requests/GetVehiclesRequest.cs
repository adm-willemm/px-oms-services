

namespace OMS.WMS.FleetManagement.Data.Requests;

public class GetVehiclesRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetVehiclesFilter Filter { get; set; } = new Filters.GetVehiclesFilter();
}
