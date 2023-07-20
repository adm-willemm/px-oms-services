namespace OMS.WMS.CaseManagement.Api.Infrastructure.Models.Responses
{
    public record CrmOutputPaginatedData
    {
        public int TotalCases { get; set; } = 0;
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public int PageSize { get; set; } = 0;
        public int TotalCount { get; set; } = 0;
        public List<CrmCaseOutputModel>? CrmCaseData { get; set; }
    }

    public record CrmCaseOutputModel
    {
        public Guid? Id { get; set; }
        public int? CRMServiceTypeId { get; set; }
        public Guid? RegionId { get; set; } 
        public string? Location { get; set; }
        public int? CaseStatusId { get; set; }
        public int? CRMRequestTypeId { get; set; }
        public int? CRMCaseCategoryId { get; set; }
        public int? CRMServiceCaseItemId { get; set; }
        public int? CRMCaseStatusId { get; set; }
        public Guid? CompanyId { get; set; }
        public string? ReferenceNo { get; set; }
        public string? Description { get; set; }
        public Guid? ReferenceCRMCaseId { get; set; }
        public int? CurrentStatusId { get; set; }
        public double? MTTRES { get; set; }
        public double? MTTRSLV { get; set; }
        public double? MTTCLS { get; set; }
        public double? MTTVRFY { get; set; }
        public bool IsDeleted { get; set; }
        public bool? IsActive { get; set; }
        public DateTimeOffset? Created { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTimeOffset? Modified { get; set; }
        public Guid? ModifiedBy { get; set; }

        // CRM CASE RETAILER SELECTION
        public DistributorDetailsModel? DistributorDetails { get; set; } 

        // CRM CASE CATEGORY
        public CRMCaseCategoryModel? CRMCaseCategory { get; set; }

        // CRM ASSIGNED TEAM SELECTION
        public CRMCaseAssignedToTeamModel? CRMCaseAssignedToTeam { get; set; }

        // CRM ASSIGNED USER SELECTION
        public CRMCaseAssignedToUserModel? CRMCaseAssignedToUser { get; set; }

        // CRM CASE DOCUMENT SELECTION
        public List<CRMCaseDocumentModel>? CRMCaseDocuments { get; set; }

        // CRM CASE NOTE SELECTION
        public List<CRMCaseNoteModel>? CRMCaseNotes { get; set; }

        // CRM CASE STATUS SELECTION
        public CRMCaseStatusModel? CRMCaseStatus { get; set; }

        // CRM CASE STATUS CHANGE SELECTION
        public List<CRMCaseStatusChangeModel>? CRMCaseStatusChanges { get; set; }
    }

    public class CRMCaseCategoryModel
    {
        public Guid CRMTeamId { get; set; }
        public string? Description { get; set; }
    }

    public class CRMCaseAssignedToTeamModel
    {
        public Guid? CRMCaseId { get; set; } = null;
        public Guid? CRMTeamId { get; set; }
        public string? Description { get; set; }
    }

    public class CRMCaseAssignedToUserModel
    {
        public Guid? CRMCaseId { get; set; } = null;
        public Guid? PersonId { get; set; }
        public int? TitleId { get; set; }
        public int? GenderId { get; set; }
        public int? DesignationId { get; set; }
        public string? FirstName { get; set; }
        public string? Surname { get; set; }
        public string? OtherName { get; set; }
        public DateTime? DOB { get; set; }
        public string? IDNumber { get; set; }
        public string? PassportNumber { get; set; }
        public string? EmployeeNumber { get; set; }
        public string? Department { get; set; }
    }

    public class CRMCaseDocumentModel
    { 
        public Guid CRMCaseId { get; set; }
        public Guid DocumentId { get; set; }
        public int CRMCaseDocumentStatusId { get; set; }
        public Guid? ReferenceNo { get; set; }
    }

    public class CRMCaseDocumentStatusModel
    {
        public string? DocumentStatusCode { get; set; }
        public string? DocumentStatusDescription { get; set; }
        public int DocumentStatusSortId { get; set; }
    }

    public class CRMCaseNoteModel
    {
        public Guid? CRMCaseId { get; set; }
        public string? CaseNoteDescription { get; set; }
    }

    public class CRMCaseStatusModel
    {
        public int? CaseStatusId { get; set; }
        public string? CaseStatusDescription { get; set; }
        public string? CaseStatusCode { get; set; }
    }

    public class CRMCaseStatusChangeModel
    {
        public Guid? CRMCaseId { get; set; }
        public int? CRMCaseStatusId { get; set; }
        public Guid? AssignedToUserId { get; set; }
        public string? Comment { get; set; }
    }

    public class DistributorDetailsModel 
    { 
        public Guid? RegionId { get; set; }
        public string? DistributorName { get;}
        public string? DistributorType { get;}
        public string? DistributorLocation { get;} 
    }

}
