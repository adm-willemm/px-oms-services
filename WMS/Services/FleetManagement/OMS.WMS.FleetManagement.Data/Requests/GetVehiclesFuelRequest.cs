

namespace OMS.WMS.FleetManagement.Data.Requests;

public class GetVehiclesFuelRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetVehiclesFuelFilter Filter { get; set; } = new Filters.GetVehiclesFuelFilter();
}
