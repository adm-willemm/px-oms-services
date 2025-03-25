
namespace OMS.WMS.Workflow.Domain.Models.Queries;

public record GetWorkflowActionsForStockTicketQuery(Guid cid) : MediatR.IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
