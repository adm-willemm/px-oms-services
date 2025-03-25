
using BuildingBlocks.Domain.Models.Response;
using MediatR;
namespace OMS.WMS.Workflow.Service.Command.StockTicketWorkflow;


public record UpdateStockTicketWorkflowCommand(BuildingBlocks.Domain.Models.StockTicketWorkflowDto model) : IRequest<OMSResponse> { }