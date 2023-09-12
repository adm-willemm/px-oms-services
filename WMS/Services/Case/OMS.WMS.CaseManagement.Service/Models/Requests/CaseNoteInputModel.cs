namespace OMS.WMS.CaseManagement.Service.Models.Requests
{
    public abstract record CaseNoteInputModel : BaseInputModel
    {
        public string? Note { get; set; }
    }

    public record AddCaseNoteInputModel : CaseNoteInputModel { public Guid CaseId { get; set; } }

    public record UpdateCaseNoteInputModel : CaseNoteInputModel { public Guid NoteId { get; set; } } 
}
