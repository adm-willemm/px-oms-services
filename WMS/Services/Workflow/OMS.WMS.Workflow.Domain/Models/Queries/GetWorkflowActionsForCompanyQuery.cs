
namespace OMS.WMS.Workflow.Domain.Models.Queries;

public record GetWorkflowActionsForCompanyQuery(Guid cid) : MediatR.IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
