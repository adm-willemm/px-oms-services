
namespace OMS.WMS.Workflow.Domain.Models.Queries;

public record GetJobCardWorkflowByIdQuery(Guid Id) : MediatR.IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
