namespace OMS.WMS.CaseManagement.Service.Models.Input
{
    public record AssignJobCardToUserInputModel : BaseInputModel
    {
        public Guid JobCardId { get; set; } 
        public Guid AssignToUserId { get; set; }
        public string? Comment { get; set; } 
    }
}
