namespace OMS.WMS.CaseManagement.Service.Models.Output
{
    public record CrmCaseNoteOutputModel
    {
        public Guid NoteId { get; set; }
        public string? Note { get; set; }
        public DateTime? Created { get; set; }
        public string? CreatedBy { get; set; }
    }
}
