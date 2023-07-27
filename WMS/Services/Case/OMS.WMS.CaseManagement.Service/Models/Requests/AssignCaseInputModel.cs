namespace OMS.WMS.CaseManagement.Service.Models.Requests
{
    public record AssignCaseInputModel : BaseInputModel
    {
        public Guid CaseId { get; set; }  
        public Guid AssignToTeamId { get; set; }   
        public Guid AssignToUserId { get; set; }
        public string? Comment { get; set; }
    }
}
 