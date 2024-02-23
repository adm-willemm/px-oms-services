namespace OMS.WMS.CaseManagement.Api.Request;

public abstract record CaseNoteRequest
{
    public string? Note { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid ModifiedBy { get; set; }

    public DateTimeOffset Modified { get; set; }
}
public record AddCaseNoteRequest : CaseNoteRequest
{
    public Guid CaseId { get; set; }

}

public record UpdateCaseNoteRequest : CaseNoteRequest
{
    public Guid NoteId { get; set; }
}

public record DeleteCaseNoteRequest : CaseNoteRequest
{ 
    public Guid NoteId { get; set; } 
}