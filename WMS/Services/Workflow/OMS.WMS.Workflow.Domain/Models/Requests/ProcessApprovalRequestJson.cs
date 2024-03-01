
using System.Text.Json.Serialization;

namespace OMS.WMS.Workflow.Domain.Models.Requests;

public class ProcessApprovalRequestJson
{
    [JsonPropertyName("wftype")]
    public string WFTypeCode { get; set; }
    [JsonPropertyName("contextid")]
    public Guid ContextId { get; set; }
    [JsonPropertyName("note")]
    public string Note { get; set; } = string.Empty;
    [JsonPropertyName("usrid")]
    public Guid CurrentUserId { get; set; }
    [JsonPropertyName("ahid")]
    public Guid ApprovalHeaderId { get; set; }
    [JsonPropertyName("aeid")]
    public Guid ApprovalEvidenceId { get; set; }
    /// <summary>
    /// status response from approvers, can only be: 3-REJ\4-APP\6-CAN
    /// </summary>
    [JsonPropertyName("stsid")]
    public int StatusId { get; set; }
}
