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

    public Guid? AssignedToTeamId { get; set; } = Guid.Empty;

    public string AssignedToUserFirstName { get; set; } = "";

    public string AssignedToUserSurname { get; set; } = "";

    public string AssignedToUserEmployeeNumber { get; set; } = "";

    public string AssignedToUserIDNumber { get; set; } = "";

    public string AssignedToUserPassportNumber { get; set; } = "";

    public Guid? AssignedByMeToFA { get; set; } = Guid.Empty;

    public Guid? AssignedToFA { get; set; } = Guid.Empty;

    public bool? IsCallCenterCRMCase { get; set; } = null;

    public Guid? RegionId { get; set; } = Guid.Empty;

    public bool? IsResolved { get; set; }

    public bool? Open { get; set; }

    public bool? Updated { get; set; }

    public bool? Closed { get; set; }

    public bool? Assigned { get; set; }

    public bool? Overdue { get; set; }

    public bool? New { get; set; }

    public bool? Resolved { get; set; }

    public string RetailerId { get; set; } = "";
    public string ReportedByFullName { get; set; } = "";
    public string ReportedByContactNumber { get; set; } = "";

    public int? ChannelId { get; set; }

    public string ShortDescription { get; set; } = "";

    public string RootCause { get; set; } = "";

    public int? ShortDescriptionId { get; set; }

    public int? RootCauseId { get; set; }

    public string CompanyName { get; set; } = "";



    public bool MustApplyFilter()
    {
        return
            this.CompanyId.HasValue && (this.CompanyId.Value != Guid.Empty) ||
            this.AssignedToTeamId.HasValue && (this.AssignedToTeamId.Value != Guid.Empty) ||
             this.AssignedByMeToFA.HasValue && (this.AssignedByMeToFA.Value != Guid.Empty) ||
             this.AssignedToFA.HasValue && (this.AssignedToFA.Value != Guid.Empty) ||
            this.IsActive.HasValue ||
            this.IsCallCenterCRMCase.HasValue ||
            this.IsResolved.HasValue ||
            this.Open.HasValue ||
            this.Updated.HasValue ||
            this.Closed.HasValue ||
            this.Assigned.HasValue ||
            this.Overdue.HasValue ||
            this.Resolved.HasValue ||
            this.New.HasValue ||
            this.RegionId.HasValue && (this.RegionId.Value != Guid.Empty) ||
            !string.IsNullOrEmpty(this.TradingAs) ||
            !string.IsNullOrEmpty(this.CompanyName) ||
            !string.IsNullOrEmpty(this.AssignedToUserFirstName) ||
            !string.IsNullOrEmpty(this.AssignedToUserSurname) ||
            !string.IsNullOrEmpty(this.AssignedToUserEmployeeNumber) ||
            !string.IsNullOrEmpty(this.AssignedToUserIDNumber) ||
            !string.IsNullOrEmpty(this.AssignedToUserPassportNumber) ||
            !string.IsNullOrEmpty(this.ReferenceNo) ||
            !string.IsNullOrEmpty(this.CustReferenceNo) ||
            !string.IsNullOrEmpty(this.Description) ||
            !string.IsNullOrEmpty(this.ProblemDetail) ||
            !string.IsNullOrEmpty(this.RetailerId) ||
            !string.IsNullOrEmpty(this.ReportedByFullName) ||
            !string.IsNullOrEmpty(this.ReportedByContactNumber) ||
            !string.IsNullOrEmpty(this.ShortDescription) ||
            !string.IsNullOrEmpty(this.RootCause) ||
            this.CRMCaseStatusId.HasValue ||
            this.CRMCaseTypeId.HasValue ||
            this.CRMCaseServiceTypeId.HasValue ||
            this.CRMCaseRequestTypeId.HasValue ||
            this.CRMCaseCategoryId.HasValue ||
            this.CRMCaseProblemTypeId.HasValue ||
            this.CRMCaseProblemReasonId.HasValue ||
            this.ShortDescriptionId.HasValue ||
            this.RootCauseId.HasValue ||
            this.ChannelId.HasValue ||
            this.CRMCaseResolutionTypeId.HasValue;
    }
}
