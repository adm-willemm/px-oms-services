

namespace OMS.WMS.Company.Data.Requests;

public class GetRegionsRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetRegionsFilter Filter { get; set; } = new Filters.GetRegionsFilter();
}
