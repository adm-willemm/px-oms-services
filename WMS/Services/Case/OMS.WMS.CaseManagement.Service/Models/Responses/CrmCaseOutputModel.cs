namespace OMS.WMS.CaseManagement.Service.Models.Responses
{
    public record CrmOutputPaginatedData
    {
        public int TotalCases { get; set; } = 0;
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public int PageSize { get; set; } = 0;
        public List<CrmCaseOutputModel>? CrmCaseData { get; set; }
    }

    public record CrmCaseOutputModel
    {
        public Guid? Id { get; set; }
        public Guid? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public int? ServiceTypeId { get; set; }
        public string? ServiceType { get; set; }
        public int? RequestTypeId { get; set; }
        public string? RequestType { get; set; }
        public int? CaseCategoryId { get; set; }
        public string? CaseCategory { get; set; }
        public int? ServiceCaseItemId { get; set; }
        public string? ServiceCaseItem { get; set; }
        public int? CaseStatusId { get; set; }
        public int? CurrentStatusId { get; set; } 
        public string? CaseStatusCode { get; set; } 
        public string? CaseStatus { get; set; } 
        public string? CaseStatusDescription { get; set; }  
        public Guid? RegionId { get; set; }
        public string? Location { get; set; }
        public string? ReferenceNo { get; set; }
        public string? Description { get; set; }
        public Guid? ReferenceCRMCaseId { get; set; }
        public double? MTTRES { get; set; }
        public double? MTTRSLV { get; set; }
        public double? MTTCLS { get; set; }
        public double? MTTVRFY { get; set; }
        public DateTimeOffset? Created { get; set; }
        public Guid? CreatedBy { get; set; }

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
        public Guid? CaseId { get; set; } = null;
        public Guid? TeamId { get; set; }
        public string? TeamName { get; set; }
    }

    public class CRMCaseAssignedToUserModel
    {
        public Guid? CaseId { get; set; } = null;
        public Guid? PersonId { get; set; }
        public int? TitleId { get; set; }
        public string? Title { get; set; } 
        public int? GenderId { get; set; }
        public string? Gender { get; set; }
        public int? DesignationId { get; set; } 
        public string? Designation { get; set; }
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
        public Guid CaseId { get; set; }
        public Guid DocumentId { get; set; }
        public int CaseDocumentStatusId { get; set; }
        public string? CaseDocumentStatus { get; set; }
        public Guid? DocumentReferenceNo { get; set; } 
    }

    public class CRMCaseDocumentStatusModel
    {
        public string? DocumentStatusCode { get; set; }
        public string? DocumentStatusDescription { get; set; }
        public int DocumentStatusSortId { get; set; }
    }

    public class CRMCaseNoteModel
    {
        public Guid? CaseId { get; set; }
        public Guid? CaseNoteId { get; set; } 
        public string? CaseNote { get; set; }
    }

    public class CRMCaseStatusModel
    {
        public int? CaseStatusChangeId { get; set; }
        public int? AssignedToUserId { get; set; }
        public string? CaseStatus { get; set; }
        public string? CaseStatusCode { get; set; }
    }

    public class CRMCaseStatusChangeModel
    {
        public Guid? CaseId { get; set; } 
        public int? CaseStatusChangeId { get; set; } 
        public string? CaseStatus { get; set; }
        public Guid? AssignedToUserId { get; set; }
        public string? Comment { get; set; }
        public int SortId { get; set; } 
    }

    public class DistributorDetailsModel
    {
        public Guid? RegionId { get; set; }
        public string? DistributorName { get; }
        public string? DistributorType { get; }
        public string? DistributorLocation { get; }
    }

}
