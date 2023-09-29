namespace OMS.WMS.CaseManagement.Service.Models.Input
{
    public record DeleteCaseNoteInputModel : BaseInputModel
    {
        public Guid NoteId { get; set; }
    }
}
