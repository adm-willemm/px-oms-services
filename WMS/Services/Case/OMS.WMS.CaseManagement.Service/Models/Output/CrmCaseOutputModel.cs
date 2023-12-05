using System.Text.Json;
using System.Text.Json.Serialization;

namespace OMS.WMS.CaseManagement.Service.Models.Output
{
    public record CrmCaseOutputPaginatedData : PageDetails
    {
        public int TotalCases { get; set; } = 0;

        [JsonPropertyOrder(2)]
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
        public string? CRMCaseProblemReasonOther { get; set; }
        public int? CRMCaseResolutionTypeId { get; set; }
        public string? CRMCaseResolutionTypeOther { get; set; }
        public Guid? CompanyId { get; set; }
        public Guid? CompanyContactPersonId { get; set; }
        public Guid? CompanyAddressId { get; set; }
        public string? ReferenceNo { get; set; }
        public string? CustReferenceNo { get; set; }
        public string? Description { get; set; }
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
        public CaseAssignedToTeam? CRMCaseAssignedToTeam { get; set; } = null;
        public CaseAssignedToUser? CRMCaseAssignedToUser { get; set; } = null;
        public CaseCategory CRMCaseCategory { get; set; } = null!;
        public CasePriority CRMCasePriority { get; set; } = null!;
        public CaseProblemReason CRMCaseProblemReason { get; set; } = null!;
        public CaseProblemType CRMCaseProblemType { get; set; } = null!;
        public CaseRequestType CRMCaseRequestType { get; set; } = null!;
        public CaseResolutionType CRMCaseResolutionType { get; set; } = null!;
        public CaseServiceType CRMCaseServiceType { get; set; } = null!;
        public CaseStatus CRMCaseStatus { get; set; } = null!;
        //public ICollection<CaseStatusChange> CRMCaseStatusChanges { get; set; } = new List<CaseStatusChange>();
        public CaseType CRMCaseType { get; set; } = null!;
        public CaseCompany? Company { get; set; }
        public CaseAddress? CompanyAddress { get; set; }
        public CrmPerson? CompanyContactPerson { get; set; }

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
        public AssignedCrmTeam CRMTeam { get; set; } = null!;
    }

    public record CaseAssignedToUser
    {
        public Guid CRMCaseId { get; set; } 
        public Guid PersonId { get; set; }
        public CrmPerson Person { get; set; } = null!;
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
    
    public record CrmDesignation : BaseOutputModel
    {
    }    
    
    public record CrmGender : BaseOutputModel 
    {
    }
    public record CrmTitle : BaseOutputModel  
    {
    }
    public record CrmUserProfile : BaseOutputModel 
    {
    }     
    
    public record AssignedCrmTeam : BaseOutputModel 
    {
    }

    public record CrmPerson
    {
        public Guid CompanyId { get; set; }

        public int? UserProfileId { get; set; }

        public int TitleId { get; set; }

        public int GenderId { get; set; }

        public int DesignationId { get; set; }

        public string? FirstName { get; set; }

        public string? Surname { get; set; }

        public string? OtherName { get; set; }

        public DateTime? DOB { get; set; }

        public string? IDNumber { get; set; }

        public string? PassportNumber { get; set; }

        public string? EmployeeNumber { get; set; }

        public string? Department { get; set; }

        public CrmDesignation? Designation { get; set; } 

        public CrmGender? Gender { get; set; }

        public CrmTitle? Title { get; set; }

        public CrmUserProfile? UserProfile { get; set; }
    }


    public record CaseCompany
    {
        public Guid Id { get; set; }
        public Guid? ParentCompanyId { get; set; }
        public int CompanyTypeId { get; set; }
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


    public record CrmCaseExportOutputModel 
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
        public string? CRMCaseProblemReasonOther { get; set; }
        public int? CRMCaseResolutionTypeId { get; set; }
        public string? CRMCaseResolutionTypeOther { get; set; }
        public Guid? CompanyId { get; set; }
        public Guid? CompanyContactPersonId { get; set; }
        public Guid? CompanyAddressId { get; set; }
        public string? ReferenceNo { get; set; }
        public string? CustReferenceNo { get; set; }
        public string? Description { get; set; }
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
        public CaseAssignedToTeam? CRMCaseAssignedToTeam { get; set; } = null;
        public CaseAssignedToUser? CRMCaseAssignedToUser { get; set; } = null;
        public CaseCategory CRMCaseCategory { get; set; } = null!;
        public CasePriority CRMCasePriority { get; set; } = null!;
        public CaseProblemReason CRMCaseProblemReason { get; set; } = null!;
        public CaseProblemType CRMCaseProblemType { get; set; } = null!;
        public CaseRequestType CRMCaseRequestType { get; set; } = null!;
        public CaseResolutionType CRMCaseResolutionType { get; set; } = null!;
        public CaseServiceType CRMCaseServiceType { get; set; } = null!;
        public CaseStatus CRMCaseStatus { get; set; } = null!;
        //public ICollection<CaseStatusChange> CRMCaseStatusChanges { get; set; } = new List<CaseStatusChange>();
        public CaseType CRMCaseType { get; set; } = null!;
        public CaseCompany? Company { get; set; }
        public CrmPerson? CompanyContactPerson { get; set; } 

        //public virtual Address? CompanyAddress { get; set; }

        //public virtual Person? CompanyContactPerson { get; set; }




        //// CRM CASE RETAILER SELECTION
        //public CompanyDetailsModel? CompanyDetails { get; set; }

        //// COMPANY CONTACT PERSON
        //public CompanyContactPersonDetailsModel? ContactPersonDetails { get; set; }

    }


    public record CaseAddress 
    {
        public Guid Id { get; set; }

        public Guid? RegionId { get; set; }

        public string Line1 { get; set; } = null!;

        public string Line2 { get; set; } = null!;

        public string Line3 { get; set; } = null!;

        public string Line4 { get; set; } = null!;

        public string PostalCode { get; set; } = null!;

        public string? City { get; set; }

        public int? ProvinceId { get; set; }

        public string GPSCoOrdinates { get; set; } = null!;

        public string SalesArea { get; set; } = null!;

        public bool IsDeleted { get; set; }

        public bool IsActive { get; set; }

    }



















}
