using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.StockTicket.Service.Query.WorkFlow
{
    public record GetWorkFlowByIdQuery(Guid workFlowId) : IRequest<OMSResponse> { }
}