

namespace OMS.WMS.FleetManagement.Data.Requests;

public class GetVehiclesReturnRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetVehiclesReturnFilter Filter { get; set; } = new Filters.GetVehiclesReturnFilter();
}
