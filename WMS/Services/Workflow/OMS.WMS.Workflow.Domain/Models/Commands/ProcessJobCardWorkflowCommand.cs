
namespace OMS.WMS.Workflow.Domain.Models.Commands;

public record ProcessJobCardWorkflowCommand(Requests.ProcessWorkflowItemRequest request) : MediatR.IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
