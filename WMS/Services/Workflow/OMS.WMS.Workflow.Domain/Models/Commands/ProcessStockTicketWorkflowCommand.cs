
namespace OMS.WMS.Workflow.Domain.Models.Commands;

public record ProcessStockTicketWorkflowCommand(Requests.ProcessWorkflowItemRequest request) : MediatR.IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
