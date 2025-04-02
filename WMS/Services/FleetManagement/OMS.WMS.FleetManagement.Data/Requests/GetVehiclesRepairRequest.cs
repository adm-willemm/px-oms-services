

namespace OMS.WMS.FleetManagement.Data.Requests;

public class GetVehiclesRepairRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetVehiclesRepairFilter Filter { get; set; } = new Filters.GetVehiclesRepairFilter();
}
