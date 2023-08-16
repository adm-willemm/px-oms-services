using Newtonsoft.Json;

namespace OMS.WMS.CaseManagement.Service.Models.Responses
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
        public int CaseTypeId { get; set; }
        public string? CaseType { get; set; }
        public int CaseStatusId { get; set; }
        public string? CaseStatus { get; set; }
        public int CasePriorityId { get; set; }
        public string? CasePriority { get; set; }
        public int CaseAreaId { get; set; }
        public string? CaseArea { get; set; }
        public int CaseSourceId { get; set; }
        public string? CaseSource { get; set; }
        public int CaseProblemTypeId { get; set; }
        public string? CaseProblemType { get; set; }
        public int CaseSolutionTypeId { get; set; }
        public string? CaseSolutionType { get; set; }
        public int CaseWorkflowStateId { get; set; }
        public string? CaseProblemTypeOther { get; set; }
        public string? CaseSolutionTypeOther { get; set; }
        public string? PostalCode { get; set; }
        public string? AssignedTeam { get; set; }
        public string? AssignedPerson { get; set; }
        public string? ReferenceNo { get; set; }
        public string? CustReferenceNo { get; set; }
        public string? Description { get; set; }
        public string? ProblemDetail { get; set; }
        public Guid ReferenceCRMCaseId { get; set; }
        public int CurrentStatusId { get; set; }
        public DateTime Created { get; set; }
        public string? CreatedBy { get; set; }

        // CRM CASE RETAILER SELECTION
        public CompanyDetailsModel? CompanyDetails { get; set; }

        // COMPANY CONTACT PERSON
        public CompanyContactPersonDetailsModel? ContactPersonDetails { get; set; } 

    }

    public record CrmCaseOutputEvaluatedModel 
    {
        public Guid Id { get; set; }
        public int CaseTypeId { get; set; }
        public string? CaseType { get; set; }
        public int CaseStatusId { get; set; }
        public string? CaseStatus { get; set; }
        public int CasePriorityId { get; set; }
        public string? CasePriority { get; set; }
        public int CaseAreaId { get; set; }
        public string? CaseArea { get; set; }
        public int CaseSourceId { get; set; }
        public string? CaseSource { get; set; }
        public int CaseProblemTypeId { get; set; }
        public string? CaseProblemType { get; set; }
        public int CaseSolutionTypeId { get; set; }
        public string? CaseSolutionType { get; set; }
        public int CaseWorkflowStateId { get; set; }
        public string? CaseProblemTypeOther { get; set; }
        public string? CaseSolutionTypeOther { get; set; }
        public string? PostalCode { get; set; }
        public string? AssignedTeam { get; set; }
        public string? AssignedPerson { get; set; }
        public string? ReferenceNo { get; set; }
        public string? CustReferenceNo { get; set; }
        public string? Description { get; set; }
        public string? ProblemDetail { get; set; }
        public Guid ReferenceCRMCaseId { get; set; }
        public int CurrentStatusId { get; set; }
        public DateTime Created { get; set; }
        public string? CreatedBy { get; set; }

        // CRM CASE RETAILER SELECTION
        public Guid RegionId { get; set; }
        public Guid CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public string? TradingAs { get; set; }
        public Guid CompanyAddressId { get; set; }
        public string? Line1 { get; set; }
        public string? Line2 { get; set; }
        public string? Line3 { get; set; }
        public string? Line4 { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public string? Country { get; set; }

        // COMPANY CONTACT PERSON
        public Guid CompanyContactPersonId { get; set; }
        public string? ContactGender { get; set; }
        public string? ContactTitle { get; set; }
        public string? ContactFirstName { get; set; }
        public string? ContactOtherName { get; set; }
        public string? ContactSurname { get; set; }
        public string? ContactDesignation { get; set; }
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
    public class CompanyContactPersonDetailsModel 
    {
        public Guid CompanyContactPersonId { get; set; }
        public string? ContactGender { get; set; }
        public string? ContactTitle { get; set; }
        public string? ContactFirstName { get; set; }
        public string? ContactOtherName { get; set; }
        public string? ContactSurname { get; set; }
        public string? ContactDesignation { get; set; }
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
        public int? SortId { get; set; } 
    }

    public class CompanyDetailsModel 
    {
        public Guid RegionId { get; set; }
        public Guid CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public string? TradingAs { get; set; }
        public Guid CompanyAddressId { get; set; }
        public string? Line1 { get; set; }
        public string? Line2 { get; set; }
        public string? Line3 { get; set; }
        public string? Line4 { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public string? Country { get; set; }
    }

}
