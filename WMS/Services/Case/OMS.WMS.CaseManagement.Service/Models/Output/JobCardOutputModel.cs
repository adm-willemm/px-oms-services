using System.Text.Json;
using System.Text.Json.Serialization;

namespace OMS.WMS.CaseManagement.Service.Models.Output
{
    public record JobCardOutputPaginatedData : PageDetails
    {
        public int TotalJobCards { get; set; } = 0;  

        [JsonPropertyOrder(2)]
        public List<JobCardOutputModel>? JobCardData { get; set; }
    }

    public record JobCardOutputModel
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

        public int? JobCardResolutionType1Id { get; set; }

        public int? JobCardResolutionType2Id { get; set; }

        public int? JobCardResolutionType3Id { get; set; }

        public virtual Person? AssignedTo { get; set; }
        public virtual CrmJobCardStatus? CurrentStatus { get; set; }
        public virtual CrmJobCardCaseDetail? JobCardCaseDetail { get; set; }
        public virtual CrmJobCardType? JobCardType { get; set; }
        public virtual ICollection<CrmJobCardStatusChange>? JobCardStatusChanges { get; set; }
        public virtual ICollection<CrmJobCardOperatingTime>? JobCardOperatingTimes { get; set; }

        public virtual JobCardResolutionType1? JobCardResolutionType1 { get; set; }

        public virtual JobCardResolutionType2? JobCardResolutionType2 { get; set; }

        public virtual JobCardResolutionType3? JobCardResolutionType3 { get; set; }
    }



    public record CrmJobCardStatus : BaseOutputModel
    {
    }
    public record CrmJobCardStatusChange
    {
        public int Id { get; set; }
        public Guid JobCardId { get; set; }
        public int JobCardStatusId { get; set; }
        public int SortId { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset Created { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTimeOffset? Modified { get; set; }
        public Guid? ModifiedBy { get; set; }
        public int? ODOReading { get; set; }
        public Guid? AssignedToId { get; set; }
        public string? GPSCoOrdinates { get; set; }
        public string? Comment { get; set; }
        public CrmJobCardStatus? JobCardStatus { get; set; }
    }

    public record CrmJobCardCaseDetail 
    {
        public Guid JobCardId { get; set; }
        public string? RetailerId { get; set; }
        public string? ReferenceNo { get; set; }
        public string? CustReferenceNo { get; set; }
        public string? RouteNumber { get; set; }
        public string? Description { get; set; }
        public string? ProblemDetail { get; set; }
        public string? SalesRegionName { get; set; }
        public string? TeamName { get; set; }
        public string? ProblemShortDescription { get; set; }
        public int? ProblemTypeId { get; set; }
        public string? ProblemDescription { get; set; }
        public string? CompanyName { get; set; }
        public string? ContactName { get; set; }
        public string? ContactNumber { get; set; }
        public Guid? AddressRegionId { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? AddressLine3 { get; set; }
        public string? AddressLine4 { get; set; }
        public string? AddressPostalCode { get; set; }
        public string? AddressCity { get; set; }
        public string? GPSCoOrdinates { get; set; }
    }

    public record CrmJobCardType : BaseOutputModel
    {
    }

    public record JobCardExportOutputModel 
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
        public virtual CrmJobCardStatus? CurrentStatus { get; set; }
        public virtual CrmJobCardCaseDetail? JobCardCaseDetail { get; set; }
        public virtual CrmJobCardType? JobCardType { get; set; }
    }

    public record CrmJobCardOperatingTime
    {
        public Guid? Id { get; set; }
        public Guid? JobCardId { get; set; }
        public int? JobCardStatusId { get; set; }
        public virtual JobCardStatus? JobCardStatus { get; set; }
        public DateTimeOffset RecordedAt { get; set; }
        public string? OdometerReading { get; set; }
        public string? GPSCoOrdinates { get; set; }
    }

}
