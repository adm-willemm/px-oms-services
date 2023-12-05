namespace OMS.WMS.CaseManagement.Api.Request;

public record AssignCaseToTeamRequest
{
    public Guid? CaseId { get; set; }
    public Guid? AssignToTeamId { get; set; }
    public string? Comment { get; set; }
}

public record AssignCaseToUserRequest 
{
    public Guid? CaseId { get; set; }
    public Guid? AssignToUserId { get; set; }
    public string? Comment { get; set; }
}

