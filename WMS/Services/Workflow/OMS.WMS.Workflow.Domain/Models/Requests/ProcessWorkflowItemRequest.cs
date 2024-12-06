
using System.Text.Json.Serialization;

namespace OMS.WMS.Workflow.Domain.Models.Requests;

public class ProcessWorkflowItemRequest
{
    public Guid ContextId { get; set; }
    public int WorkflowActionId { get; set; }
    public Guid CurrentUserId { get; set; }
    public System.Text.Json.JsonElement? ActionModel { get; set; }

    public string? EntityCode { get; set; }
    public string? EntityReferenceId { get; set; }

    public int? EntityVersionId { get; set; }

    public int? ODOReading { get; set; }

    public Guid? AssignedToId { get; set; }

    public string? GPSCoOrdinates { get; set; }

    public int? JobCardResolutionType1Id { get; set; }

    public int? JobCardResolutionType2Id { get; set; }

    public int? JobCardResolutionType3Id { get; set; }

    public string? Comment { get; set; }

    public DateTimeOffset Created { get; set; } = DateTimeOffset.Now;
}
