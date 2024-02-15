
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Workflow.Domain.Models.Requests;

namespace OMS.WMS.Workflow.Domain.Models.Commands;

//public record ProcessStockTicketWorkflowCommand(Requests.ProcessWorkflowItemRequest request, WorkflowActionModel actionModel) : MediatR.IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }

public record ProcessStockTicketWorkflowCommand(ProcessWorkflowItemRequest request) : IRequest<OMSResponse> { }
