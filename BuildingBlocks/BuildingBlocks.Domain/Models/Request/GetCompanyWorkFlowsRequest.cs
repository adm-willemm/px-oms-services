using BuildingBlocks.Domain.Filters;

namespace BuildingBlocks.Domain.Models.Request;

public class GetCompanyWorkFlowsRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetCompanyWorkflowsFilter Filter { get; set; } = new Filters.GetCompanyWorkflowsFilter();
}
