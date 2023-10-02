namespace OMS.WMS.CaseManagement.Api.Request;

public record AssignCaseRequest
{
    public Guid? CaseId { get; set; }
    public Guid? AssignToTeamId { get; set; }
    public Guid? AssignToUserId { get; set; }
    public string? Comment { get; set; }
}
