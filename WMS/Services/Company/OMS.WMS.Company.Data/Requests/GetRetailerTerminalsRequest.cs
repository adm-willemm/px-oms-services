

namespace OMS.WMS.Company.Data.Requests;

public class GetRetailerTerminalsRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetRetailerTerminalsFilter Filter { get; set; } = new Filters.GetRetailerTerminalsFilter();
}
