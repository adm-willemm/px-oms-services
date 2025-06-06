

namespace OMS.WMS.FleetManagement.Data.Requests;

public class GetVehiclesAllocationRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetVehiclesAllocationFilter Filter { get; set; } = new Filters.GetVehiclesAllocationFilter();
}
