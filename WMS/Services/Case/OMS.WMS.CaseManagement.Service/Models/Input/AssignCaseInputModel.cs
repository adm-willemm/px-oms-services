namespace OMS.WMS.CaseManagement.Service.Models.Input
{
    public record AssignCaseToTeamInputModel : BaseInputModel
    {
        public Guid CaseId { get; set; }
        public Guid AssignToTeamId { get; set; }
        public string? Comment { get; set; }
    }

    public record AssignCaseToUserInputModel : BaseInputModel
    {
        public Guid CaseId { get; set; }
        public Guid AssignToUserId { get; set; }
        public string? Comment { get; set; } 
    }

    public record RemoveUserFromCaseInputModel : BaseInputModel
    {
        public Guid CaseId { get; set; }
        public Guid AssignedToUserId { get; set; }
        public string? Comment { get; set; }
    }
}
