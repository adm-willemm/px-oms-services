namespace OMS.WMS.CaseManagement.Api.DTO.Request;

public record AssignCaseDto 
{ 
    public Guid? CaseId { get; set; }
    public Guid? AssignToTeamId { get; set; }
    public Guid? AssignToUserId { get; set; }
    public string? Comment { get; set; } 
}
