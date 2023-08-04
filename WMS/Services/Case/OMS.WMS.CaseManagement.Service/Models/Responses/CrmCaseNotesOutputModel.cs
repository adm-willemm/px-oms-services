namespace OMS.WMS.CaseManagement.Service.Models.Responses
{
    public record CrmCaseNoteOutputModel
    {
        public Guid NoteId { get; set; } 
        public string? Note { get; set; }
    }
}
