using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.StockTicket.Service.Query.WorkFlow
{
    public record GetAllWorkFlowsQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, BuildingBlocks.Domain.Filters.GetStockTicketWorkflowsFilter Filter) : IRequest<OMSResponse> { }
}