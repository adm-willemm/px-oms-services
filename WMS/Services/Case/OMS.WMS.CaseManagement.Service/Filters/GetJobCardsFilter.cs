namespace OMS.WMS.CaseManagement.Service.Filters;

public class GetJobCardsFilter
{
    public Guid? CrmCaseId { get; set; } = Guid.Empty;
    public string? CrmCaseDescription { get; set; }
    public int? JobCardTypeId { get; set; } = null;

    public int? CurrentStatusId { get; set; } = null;
    public bool? IsActive { get; set; } = true;
    public bool? IsDeleted { get; set; } = false;

    public string Description { get; set; } = "";

    public string CompanyCKRegNo { get; set; } = "";

    public string CompanyName { get; set; } = "";

    public int? CRMCaseTypeId { get; set; } = null;

    public int? CRMCaseStatusId { get; set; } = null;

    public int? CRMCaseServiceTypeId { get; set; } = null;

    public int? CRMCaseRequestTypeId { get; set; } = null;

    public int? CRMCaseCategoryId { get; set; } = null;

    public string CRMReferenceNo { get; set; } = "";
    public string CRMCustReferenceNo { get; set; } = "";

    public string FirstName { get; set; } = "";

    public string Surname { get; set; } = "";

    public string IDNumber { get; set; } = "";
    public string PassportNumber { get; set; } = "";
    public string EmployeeNumber { get; set; } = "";

    public Guid? AssignedToId { get; set; }

    public bool MustApplyFilter()
    {
        return
            (this.JobCardTypeId.HasValue && this.JobCardTypeId.Value > 0) ||
            this.IsActive.HasValue ||
            this.IsDeleted.HasValue ||
            (this.CrmCaseId.HasValue && this.CrmCaseId.Value != Guid.Empty) ||
            (this.CurrentStatusId.HasValue && this.CurrentStatusId.Value > 0) ||
            !string.IsNullOrEmpty(this.CrmCaseDescription) ||
            !string.IsNullOrEmpty(this.Description) ||
            !string.IsNullOrEmpty(this.CompanyCKRegNo) ||
            !string.IsNullOrEmpty(this.CompanyName) ||
             (this.CRMCaseTypeId.HasValue && this.CRMCaseTypeId.Value != null) ||
              (this.CRMCaseStatusId.HasValue && this.CRMCaseStatusId.Value != null) ||
               (this.CRMCaseServiceTypeId.HasValue && this.CRMCaseServiceTypeId.Value != null) ||
                (this.CRMCaseRequestTypeId.HasValue && this.CRMCaseRequestTypeId.Value != null) ||
                 (this.CRMCaseCategoryId.HasValue && this.CRMCaseCategoryId.Value != null) ||
                   !string.IsNullOrEmpty(this.CRMReferenceNo) ||
            !string.IsNullOrEmpty(this.CRMCustReferenceNo) ||
            !string.IsNullOrEmpty(this.FirstName) ||
            !string.IsNullOrEmpty(this.Surname) ||
            !string.IsNullOrEmpty(this.IDNumber) ||
            !string.IsNullOrEmpty(this.PassportNumber) ||
            !string.IsNullOrEmpty(this.EmployeeNumber) ||
             this.AssignedToId.HasValue && (this.AssignedToId.Value != Guid.Empty);
    }
}
