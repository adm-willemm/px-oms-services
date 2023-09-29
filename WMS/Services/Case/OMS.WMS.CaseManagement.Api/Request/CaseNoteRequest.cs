namespace OMS.WMS.CaseManagement.Api.Request;

public abstract record CaseNoteRequest
{
    public string? Note { get; set; }
}
public record AddCaseNoteRequest : CaseNoteRequest 
{
    public Guid CaseId { get; set; }
}

public record UpdateCaseNoteRequest : CaseNoteRequest 
{
    public Guid NoteId { get; set; }
}

public record DeleteCaseNoteRequest { public Guid NoteId { get; set; } }