namespace OMS.WMS.CaseManagement.Service.Models.Input
{
    public abstract record CaseNoteInputModel : BaseInputModel
    {
        public string? Note { get; set; }
    }

    public record AddCaseNoteInputModel : CaseNoteInputModel
    {
        public Guid CaseId { get; set; }
        public bool IsDeleted { get => false; }
        public bool IsActive { get => true; }
    }

    public record UpdateCaseNoteInputModel : CaseNoteInputModel
    {
        public Guid NoteId { get; set; }
    }

    public record DeleteCaseNoteInputModel : BaseInputModel
    {
        public Guid NoteId { get; set; }
    }
}
