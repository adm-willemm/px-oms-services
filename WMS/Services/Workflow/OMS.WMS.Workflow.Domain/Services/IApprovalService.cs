
namespace OMS.WMS.Workflow.Domain.Services;

public interface IApprovalService
{
    Task<BuildingBlocks.Domain.Models.Response.GetApprovalsForUserResponse?> GetApprovalEvidenceById(Guid usrid, Guid aeid, CancellationToken token = default);
    Task<List<BuildingBlocks.Domain.Models.Response.GetApprovalsForUserResponse>?> GetApprovalsForUser(Guid usrid, CancellationToken token = default);
    Task<BuildingBlocks.Domain.Models.Response.GetApprovalsForUserResponse?> ProcessApproval(Models.Requests.ProcessApprovalRequest req, CancellationToken token = default);
}
