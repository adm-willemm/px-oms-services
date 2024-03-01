
namespace OMS.WMS.Workflow.Domain.Models.Requests;

public class ProcessWorkflowItemRequest
{
    public Guid ContextId { get; set; }
    public int WorkflowActionId { get; set; }
    public Guid CurrentUserId { get; set; }
    public System.Text.Json.JsonElement? ActionModel { get; set; }
}
