
namespace OMS.WMS.Workflow.Domain.Models.Queries;

public record GetStockTicketWorkflowByIdQuery(Guid Id) : MediatR.IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
