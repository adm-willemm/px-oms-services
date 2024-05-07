using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Workflow.Domain.Models.Queries
{
    public record GetAllCompanyWorkFlowsQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, BuildingBlocks.Domain.Filters.GetCompanyWorkflowsFilter Filter) : IRequest<OMSResponse> { }
}