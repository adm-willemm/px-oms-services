using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.StockTicket.Service.Query.WorkFlow
{
    public record CreateWorkFlowCommand(WorkflowDto stockTicket) : IRequest<OMSResponse> { }
}