
namespace OMS.WMS.Workflow.Domain.Models.Commands;

public record ProcessApprovalCommand(Requests.ProcessApprovalRequest request) : MediatR.IRequest<BuildingBlocks.Domain.Models.Response.OMSResponse> { }
