namespace OMS.WMS.CaseManagement.Api.DTO.Request;

public abstract record CaseNoteDto
{
    public string? Note { get; set; }
}
public record AddCaseNoteDto : CaseNoteDto 
{
    public Guid CaseId { get; set; }
}

public record UpdateCaseNoteDto : CaseNoteDto 
{
    public Guid NoteId { get; set; } 
}

public record DeleteCaseNoteDto { public Guid NoteId { get; set; } }