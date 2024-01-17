
namespace OMS.WMS.Workflow.Domain.Models.Queries;

public record GetWorkflowActionsQuery() : MediatR.IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
