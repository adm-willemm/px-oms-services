namespace OMS.WMS.CaseManagement.Service.Models.Input
{

    public record CreateJobCardInputModel : BaseInputModel 
    {
        public Guid CRMCaseId { get; set; }
        public int JobCardTypeId { get; set; }
        public int CurrentStatusId { get; set; }
        public Guid? AssignedToId { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset Created { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTimeOffset? Modified { get; set; }
        public Guid? ModifiedBy { get; set; }
        public CrmJobCardStatus? CurrentStatus { get; set; }
        public CrmJobCardCaseDetail? JobCardCaseDetail { get; set; }
        public CrmJobCardType? JobCardType { get; set; }
    }

    public record UpdateJobCardInputModel : BaseInputModel 
    {
        public Guid Id { get; set; } 
        public Guid CRMCaseId { get; set; }
        public int JobCardTypeId { get; set; }
        public int CurrentStatusId { get; set; }
        public Guid? AssignedToId { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset Created { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTimeOffset? Modified { get; set; }
        public Guid? ModifiedBy { get; set; }
        public CrmJobCardStatus? CurrentStatus { get; set; }
        public CrmJobCardCaseDetail? JobCardCaseDetail { get; set; }
        public CrmJobCardType? JobCardType { get; set; }
    }

    public record DeleteJobCardInputModel : BaseInputModel
    {
        public Guid JobCardId { get; set; } 
    }
}
