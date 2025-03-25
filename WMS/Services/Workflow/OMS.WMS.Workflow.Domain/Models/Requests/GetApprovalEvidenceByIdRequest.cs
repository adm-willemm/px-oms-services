
namespace OMS.WMS.Workflow.Domain.Models.Requests;

public class GetApprovalEvidenceByIdRequest
{
    public Guid CurrentUserId { get; set; }
    public Guid EvidenceId { get; set; }
}
