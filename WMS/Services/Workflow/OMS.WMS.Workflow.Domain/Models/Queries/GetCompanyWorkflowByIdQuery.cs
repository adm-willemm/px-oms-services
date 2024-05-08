
namespace OMS.WMS.Workflow.Domain.Models.Queries;

public record GetCompanyWorkflowByIdQuery(Guid Id) : MediatR.IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
