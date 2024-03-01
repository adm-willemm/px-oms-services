
namespace OMS.WMS.Workflow.Domain.Models.Queries;

public record GetCurrentWorkflowStepQuery(Guid stid) : MediatR.IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
