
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


    [JsonPropertyName("entitycode")]
    public string? EntityCode { get; set; }

    [JsonPropertyName("entityrefid")]
    public string? EntityReferenceId { get; set; }

    [JsonPropertyName("entityverid")]
    public int? EntityVersionId { get; set; }

    [JsonPropertyName("odoreading")]
    public int? ODOReading { get; set; }

    [JsonPropertyName("assignedtoid")]
    public Guid? AssignedToId { get; set; }

    [JsonPropertyName("gpscoordinates")]
    public string? GPSCoOrdinates { get; set; }

    [JsonPropertyName("jobcardresolutiontype1id")]
    public int? JobCardResolutionType1Id { get; set; }
    [JsonPropertyName("jobcardresolutiontype2id")]
    public int? JobCardResolutionType2Id { get; set; }
    [JsonPropertyName("jobcardresolutiontype3id")]
    public int? JobCardResolutionType3Id { get; set; }

    [JsonPropertyName("comment")]
    public string? Comment { get; set; }

    [JsonPropertyName("created")]
    public DateTimeOffset Created { get; set; }


}
