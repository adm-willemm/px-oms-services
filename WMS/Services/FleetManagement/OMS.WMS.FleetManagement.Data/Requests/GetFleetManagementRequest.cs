

namespace OMS.WMS.FleetManagement.Data.Requests;

public class GetFleetManagementRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetFleetManagementFilter Filter { get; set; } = new Filters.GetFleetManagementFilter();
}
