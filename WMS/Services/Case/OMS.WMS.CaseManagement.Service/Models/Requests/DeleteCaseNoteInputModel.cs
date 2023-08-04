namespace OMS.WMS.CaseManagement.Service.Models.Requests
{
    public record DeleteCaseNoteInputModel : BaseInputModel
    {
        public Guid NoteId { get; set; }  
    }
}
