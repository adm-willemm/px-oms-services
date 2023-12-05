namespace OMS.WMS.CaseManagement.Service.Models.Output
{
    public record CrmCaseNoteOutputModel
    {
        public Guid NoteId { get; set; }
        public string? Note { get; set; }
        public DateTimeOffset Created { get; set; }
        public string? CreatedBy { get; set; }
    }
}
