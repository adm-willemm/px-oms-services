namespace OMS.WMS.CaseManagement.Service.Filters;

public class GetCRMCasesFilter
{
    public Guid? CompanyId { get; set; } = Guid.Empty;
    public bool? IsActive { get; set; } = null;

    public string TradingAs { get; set; } = "";
    public string ReferenceNo { get; set; } = "";
    public string CustReferenceNo { get; set; } = "";
    public string Description { get; set; } = "";
    public string ProblemDetail { get; set; } = "";

    public int? CRMCaseStatusId { get; set; } = null;
    public int? CRMCaseTypeId { get; set; } = null;
    public int? CRMCaseServiceTypeId { get; set; } = null;
    public int? CRMCaseRequestTypeId { get; set; } = null;
    public int? CRMCaseCategoryId { get; set; } = null;
    public int? CRMCaseProblemTypeId { get; set; } = null;
    public int? CRMCaseProblemReasonId { get; set; } = null;
    public int? CRMCaseResolutionTypeId { get; set; } = null;

    public bool MustApplyFilter()
    {
        return
            this.CompanyId.HasValue && (this.CompanyId.Value != Guid.Empty) ||
            this.IsActive.HasValue ||
            !string.IsNullOrEmpty(this.TradingAs) ||
            !string.IsNullOrEmpty(this.ReferenceNo) ||
            !string.IsNullOrEmpty(this.CustReferenceNo) ||
            !string.IsNullOrEmpty(this.Description) ||
            !string.IsNullOrEmpty(this.ProblemDetail) ||
            this.CRMCaseStatusId.HasValue ||
            this.CRMCaseTypeId.HasValue ||
            this.CRMCaseServiceTypeId.HasValue ||
            this.CRMCaseRequestTypeId.HasValue ||
            this.CRMCaseCategoryId.HasValue ||
            this.CRMCaseProblemTypeId.HasValue ||
            this.CRMCaseProblemReasonId.HasValue ||
            this.CRMCaseResolutionTypeId.HasValue;
    }
}
