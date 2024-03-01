
namespace OMS.WMS.Workflow.Domain.Models.Queries;

public record GetApprovalsForUserQuery(Guid usrid) : MediatR.IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
