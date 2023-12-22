using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.StockTicket.Service.Query.WorkFlow
{
    public record UpdateWorkFlowCommand(WorkflowDto workFlow) : IRequest<OMSResponse> { }
}