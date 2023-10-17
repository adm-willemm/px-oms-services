using Newtonsoft.Json;

namespace OMS.WMS.CaseManagement.Service.Models.Output
{
    public record JobCardOutputPaginatedData : PageDetails
    {
        public int TotalJobCards { get; set; } = 0;  

        [JsonProperty(Order = 2)]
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
        public virtual CrmJobCardStatus? CurrentStatus { get; set; }
        public virtual CrmJobCardCaseDetail? JobCardCaseDetail { get; set; }
        public virtual CrmJobCardType JobCardType { get; set; } = null!;
    }



    public record CrmJobCardStatus : BaseOutputModel
    {
    }

    public record CrmJobCardCaseDetail 
    {
        public Guid JobCardId { get; set; }
        public string? RetailerId { get; set; }
        public string ReferenceNo { get; set; } = null!;
        public string? CustReferenceNo { get; set; }
        public string RouteNumber { get; set; } = null!;
        public string? Description { get; set; }
        public string? ProblemDetail { get; set; }
        public string SalesRegionName { get; set; } = null!;
        public string? TeamName { get; set; }
        public string ProblemShortDescription { get; set; } = null!;
        public int? ProblemTypeId { get; set; }
        public string ProblemDescription { get; set; } = null!;
        public string CompanyName { get; set; } = null!;
        public string ContactName { get; set; } = null!;
        public string ContactNumber { get; set; } = null!;
        public Guid AddressRegionId { get; set; }
        public string AddressLine1 { get; set; } = null!;
        public string AddressLine2 { get; set; } = null!;
        public string AddressLine3 { get; set; } = null!;
        public string? AddressLine4 { get; set; }
        public string? AddressPostalCode { get; set; }
        public string? AddressCity { get; set; }
        public string? GPSCoOrdinates { get; set; }
    }

    public record CrmJobCardType : BaseOutputModel
    {
    }
}
