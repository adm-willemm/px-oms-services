
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OMS.WMS.Workflow.Domain.Models.Requests;

public class ProcessWorkflowItemJson
{
    [JsonPropertyName("contextid")]
    public Guid ContextId { get; set; }
    [JsonPropertyName("usrid")]
    public Guid CurrentUserId { get; set; }
    [JsonPropertyName("wfactid")]
    public int WorkflowActionId { get; set; }
    [JsonPropertyName("act-model")]
    public JsonElement? ActionModel { get; set; } = new JsonElement { };
}
