
namespace OMS.WMS.Workflow.Domain.Models.Queries;

public record GetApprovalEvidenceByIdQuery(Requests.GetApprovalEvidenceByIdRequest request) : MediatR.IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
