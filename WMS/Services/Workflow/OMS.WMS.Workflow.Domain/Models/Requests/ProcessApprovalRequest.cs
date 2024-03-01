
using System.Drawing;

namespace OMS.WMS.Workflow.Domain.Models.Requests;

public class ProcessApprovalRequest
{
    public string WFTypeCode { get; set; }
    /// <summary>
    /// approval header
    /// </summary>
    public Guid ApprovalHeaderId { get; set; }
    public Guid ApprovalEvidenceId { get; set; }
    /// <summary>
    /// status response from approvers, can only be: 3-REJ\4-APP\6-CAN
    /// </summary>
    public int StatusId { get; set; }
    public Guid ContextId { get; set; }
    public string Note { get; set; } = string.Empty;
    public Guid CurrentUserId { get; set; }
}
