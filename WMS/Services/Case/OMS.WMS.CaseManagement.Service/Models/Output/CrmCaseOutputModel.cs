using Newtonsoft.Json;

namespace OMS.WMS.CaseManagement.Service.Models.Output
{
    public record CrmOutputPaginatedData : PageDetails
    {
        public int TotalCases { get; set; } = 0;

        [JsonProperty(Order = 2)]
        public List<CrmCaseOutputModel>? CrmCaseData { get; set; }
    }

    public record CrmCaseOutputModel
    {
        public Guid? Id { get; set; }
        public int CRMCaseStatusId { get; set; }
        public int CRMCaseTypeId { get; set; }
        public int CRMCasePriorityId { get; set; }
        public int CRMCaseServiceTypeId { get; set; }
        public int CRMCaseRequestTypeId { get; set; }
        public int CRMCaseCategoryId { get; set; }
        public int CRMCaseProblemTypeId { get; set; }
        public string? CRMCaseProblemReasonId { get; set; }
        public string? CRMCaseProblemReasonOther { get; set; } = null!;
        public int? CRMCaseResolutionTypeId { get; set; }
        public string CRMCaseResolutionTypeOther { get; set; } = null!;
        public Guid? CompanyId { get; set; }
        public Guid? CompanyContactPersonId { get; set; }
        public Guid? CompanyAddressId { get; set; }
        public string ReferenceNo { get; set; } = null!;
        public string CustReferenceNo { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? ProblemDetail { get; set; }
        public Guid? ReferenceCRMCaseId { get; set; }
        public int CurrentStatusId { get; set; }
        public double MTTRES { get; set; }
        public double MTTRSLV { get; set; }
        public double MTTCLS { get; set; }
        public double MTTVRFY { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset Created { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTimeOffset? Modified { get; set; }
        public Guid? ModifiedBy { get; set; }
        public CaseAssignedToTeam? CRMCaseAssignedToTeam { get; set; }
        public CaseAssignedToUser? CRMCaseAssignedToUser { get; set; }
        public CaseCategory CRMCaseCategory { get; set; } = null!;
        public CasePriority CRMCasePriority { get; set; } = null!;
        public CaseProblemReason CRMCaseProblemReason { get; set; } = null!;
        public CaseProblemType CRMCaseProblemType { get; set; } = null!;
        public CaseRequestType CRMCaseRequestType { get; set; } = null!;
        public CaseResolutionType CRMCaseResolutionType { get; set; } = null!;
        public CaseServiceType CRMCaseServiceType { get; set; } = null!;
        public CaseStatus CRMCaseStatus { get; set; } = null!;
        public ICollection<CaseStatusChange> CRMCaseStatusChanges { get; set; } = new List<CaseStatusChange>();
        public CaseType CRMCaseType { get; set; } = null!;
        public CaseCompany? Company { get; set; }

        //public virtual Address? CompanyAddress { get; set; }

        //public virtual Person? CompanyContactPerson { get; set; }




        //// CRM CASE RETAILER SELECTION
        //public CompanyDetailsModel? CompanyDetails { get; set; }

        //// COMPANY CONTACT PERSON
        //public CompanyContactPersonDetailsModel? ContactPersonDetails { get; set; }

    }



    public record CaseAssignedToTeam 
    {
        public Guid CRMCaseId { get; set; }
        public Guid CRMTeamId { get; set; }
        public CRMTeam CRMTeam { get; set; } = null!;
    }

    public record CaseAssignedToUser 
    {
        public Guid CRMCaseId { get; set; }
        public Guid PersonId { get; set; }
        public Person Person { get; set; } = null!;
    }

    public record CaseCategory : BaseOutputModel
    {
        //public virtual ICollection<CRMCaseServiceRequestCategoryMap> CRMCaseServiceRequestCategoryMaps { get; set; } = new List<CRMCaseServiceRequestCategoryMap>();
    }    
    
    public record CaseStatus : BaseOutputModel
    {
    }


    public record CasePriority : BaseOutputModel
    {
    }

    public record CaseProblemReason : BaseOutputModel
    {
    }

    public record CaseProblemType : BaseOutputModel
    {
    }

    public record CaseRequestType : BaseOutputModel
    {
    }    
    public record CaseResolutionType : BaseOutputModel
    {
    }    
    
    public record CaseType : BaseOutputModel
    { 
    }
    public record CaseServiceType : BaseOutputModel
    { 
    }

    public record CaseCompany 
    {
        public Guid Id { get; set; }
        public Guid? ParentCompanyId { get; set; }
        public Guid? BillToParentCompanyId { get; set; }
        public int CompanyTypeId { get; set; }
        public string CKRegNo { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string CompanyName { get; set; } = null!;
        public string TradingAs { get; set; } = null!;
        public Guid? RegionId { get; set; }
    }

    public record CaseStatusChange
    {
        public int Id { get; set; }
        public Guid CRMCaseId { get; set; }
        public int CRMCaseStatusId { get; set; }
        public Guid? AssignedToUserId { get; set; }
        public string? Comment { get; set; }
        public int SortId { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset Created { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTimeOffset? Modified { get; set; }
        public Guid? ModifiedBy { get; set; }
        //public virtual Person? AssignedToUser { get; set; }

        public CaseStatus CRMCaseStatus { get; set; } = null!;
    }





























   
}
