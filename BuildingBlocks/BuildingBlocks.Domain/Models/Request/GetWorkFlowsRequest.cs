using BuildingBlocks.Domain.Filters;

namespace BuildingBlocks.Domain.Models.Request;

public class GetWorkFlowsRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public Filters.GetStockTicketWorkflowsFilter Filter { get; set; } = new Filters.GetStockTicketWorkflowsFilter();
}
