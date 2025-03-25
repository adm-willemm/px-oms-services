
namespace BuildingBlocks.Domain.Models.Response;

public class GetApprovalsForUserResponse
{
    public Guid ids_usr_sub { get; set; }
    public int WorkflowTypeId { get; set; }
    public string WorkflowTypeCode { get; set; }
    public string WorkflowTypeDesc { get; set; }
    public Guid ApprovalHeaderId { get; set; }
    public Guid ContextId { get; set; }
    public string ContextDesc { get; set; }
    public Guid PersonId { get; set; }
    public Guid EvidenceId { get; set; }
    public string ActionRequestUrl { get; set; }
    public string Note { get; set; }
    public bool IsActive { get; set; }
    public int ApprovalEvidenceStatusId { get; set; }
    public string ApprovalEvidenceStatusCode { get; set; }
    public string ApprovalEvidenceStatusDesc { get; set; }

    public int EntityVersionId { get; set; }
    public string EntityReferenceId { get; set; }
    public string CompanyApprovalEntityCode { get; set; }
}
