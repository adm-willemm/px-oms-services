namespace OMS.WMS.CaseManagement.Service.Models.Requests
{
    public abstract record CaseNoteInputModel : BaseInputModel 
    {
        public Guid CaseId { get; set; } 
        public string? Note { get; set; }  
    }

    public record AddCaseNoteInputModel : CaseNoteInputModel { }

    public record UpdateCaseNoteInputModel : CaseNoteInputModel { }
}
 