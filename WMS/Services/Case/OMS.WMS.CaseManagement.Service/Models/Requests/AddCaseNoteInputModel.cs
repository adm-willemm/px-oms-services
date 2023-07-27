namespace OMS.WMS.CaseManagement.Service.Models.Requests
{
    public record AddCaseNoteInputModel : BaseInputModel 
    {
        public Guid CaseId { get; set; } 
        public string? Note { get; set; }  
    }
}
