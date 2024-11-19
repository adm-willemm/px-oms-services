
namespace OMS.WMS.Workflow.Domain.Models.Commands;

public record ProcessCRMCaseWorkflowCommand(Requests.ProcessWorkflowItemRequest request) : MediatR.IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
