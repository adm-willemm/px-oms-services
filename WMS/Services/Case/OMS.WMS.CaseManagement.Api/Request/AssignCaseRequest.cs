namespace OMS.WMS.CaseManagement.Api.Request;

public record AssignCaseToTeamRequest
{
    public Guid? CaseId { get; set; }
    public Guid? AssignToTeamId { get; set; }
    public string? Comment { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid ModifiedBy { get; set; }

    public DateTimeOffset Modified { get; set; }
}

public record AssignCaseToUserRequest 
{
    public Guid? CaseId { get; set; }
    public Guid? AssignToUserId { get; set; }
    public string? Comment { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid ModifiedBy { get; set; }

    public DateTimeOffset Modified { get; set; }
}

public record RemoveUserFromCaseRequest
{
    public Guid? CaseId { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public string? Comment { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid ModifiedBy { get; set; }

    public DateTimeOffset Modified { get; set; }
}

