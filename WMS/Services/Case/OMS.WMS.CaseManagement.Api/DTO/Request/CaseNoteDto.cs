namespace OMS.WMS.CaseManagement.Api.DTO.Request;

public abstract record CaseNoteDto 
{
    public Guid CaseId { get; set; }
    public string? Note { get; set; }
}
public record AddCaseNoteDto : CaseNoteDto { }

public record UpdateCaseNoteDto : CaseNoteDto { } 