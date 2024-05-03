using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Workflow.Domain.Models.Queries
{
    public record GetAllStockTicketWorkFlowsQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, BuildingBlocks.Domain.Filters.GetStockTicketWorkflowsFilter Filter) : IRequest<OMSResponse> { }
}