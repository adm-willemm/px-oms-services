namespace OMS.WMS.CaseManagement.Service.Models.Input
{

    public record CreateJobCardInputModel : BaseInputModel 
    {
        public Guid CRMCaseId { get; set; }
        public int JobCardTypeId { get; set; }
        public int CurrentStatusId { get; set; }
        public Guid? AssignedToId { get; set; }
        public bool IsDeleted { get => false; }
        public bool IsActive { get => true; }
        public DateTimeOffset Created { get => ActionDate; }
        public Guid CreatedBy { get => ActionBy; }
        public CrmJobCardCaseDetail? JobCardCaseDetail { get; set; }
    }

    public record UpdateJobCardInputModel : BaseInputModel 
    {
        public Guid JobCardId { get; set; }  
        public Guid CRMCaseId { get; set; }
        public int JobCardTypeId { get; set; }
        public int CurrentStatusId { get; set; }
        public Guid? AssignedToId { get; set; }
        public DateTimeOffset? Modified { get; set; }
        public Guid? ModifiedBy { get; set; }
        public CrmJobCardOperatingTime? JobCardOperatingTime { get; set; }
    }

    public record DeleteJobCardInputModel : BaseInputModel
    {
        public Guid JobCardId { get; set; } 
    }

    public record CrmJobCardOperatingTime 
    {
        public Guid JobCardId { get; set; }
        public int JobCardStatusId { get; set; }
        public DateTimeOffset RecordedAt { get; set; }
        public string? OdometerReading { get; set; }
        public string? GPSCoOrdinates { get; set; }
    }
}
