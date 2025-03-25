using BuildingBlocks.Domain.Models;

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
        public CrmJobCardCaseDetail? JobCardCaseDetail { get; set; }

        public List<CrmJobCardStatusChange>? JobCardStatusChanges { get; set; }
    }

    public record UpdateJobCardInputModel : BaseInputModel 
    {
        public Guid JobCardId { get; set; }  
        public int CurrentStatusId { get; set; }

        public Guid? AssignedToId { get; set; }

        public int JobCardTypeId { get; set; }

        public CrmJobCardCaseDetail? JobCardCaseDetail { get; set; }

        public List<CrmJobCardStatusChange>? JobCardStatusChanges { get; set; }
        public CrmJobCardOperatingTime? JobCardOperatingTime { get; set; }
    }

    public record DeleteJobCardInputModel : BaseInputModel
    {
        public Guid JobCardId { get; set; } 
    }

    public record CrmJobCardOperatingTime : BaseInputModel
    {
        public Guid? Id { get; set; }
        public Guid JobCardId { get; set; }
        public int JobCardStatusId { get; set; }
        public DateTimeOffset RecordedAt { get; set; }
        public string OdometerReading { get; set; } = string.Empty;
        public string GPSCoOrdinates { get; set; } = string.Empty;
    }
}
