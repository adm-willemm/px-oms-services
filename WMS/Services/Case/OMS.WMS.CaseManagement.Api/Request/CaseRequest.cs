namespace OMS.WMS.CaseManagement.Api.Request;


public record CreateCaseRequest
{
    public int? CaseTypeId { get; set; }

    public int CasePriorityId { get; set; }

    public int? CaseServiceTypeId { get; set; }

    public int CaseRequestTypeId { get; set; }

    public int? CaseCategoryId { get; set; }

    public int? CaseProblemTypeId { get; set; }

    public string? CaseProblemTypeOther { get; set; } = "";


    public string? CRMCaseRequestTypeOther { get; set; } = "";
    public int? CaseProblemReasonId { get; set; }

    public string? CaseProblemReasonOther { get; set; } = "";

    public int? CaseResolutionTypeId { get; set; } = null!;

    public string? CaseResolutionTypeOther { get; set; } = null!;
    public int? CRMCaseSourceId { get; set; }

    public int? CRMCaseChannelId { get; set; }

    public int? CRMCaseReporterTypeId { get; set; }

    public Guid? CompanyId { get; set; }

    public Guid? CompanyContactPersonId { get; set; }

    public Guid? CompanyAddressId { get; set; }
    public Guid? AssignedTeamId { get; set; }
    public Guid? AssignedPersonId { get; set; }

    public string? CustReferenceNo { get; set; } = ""!;

    public string? Description { get; set; }

    public string? ProblemDetail { get; set; }

    public Guid? ReferenceCRMCaseId { get; set; } = Guid.Empty;

    public Guid CreatedBy { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid ModifiedBy { get; set; }

    public DateTimeOffset Modified { get; set; }

    public string? CustomerFullName { get; set; } = null!;

    public string? CustomerContactNumber { get; set; } = null!;

    public string? PlayerFullName { get; set; }

    public string? PlayerMSISDNNo { get; set; }

    public string? ReportedByFullName { get; set; }

    public string? ReportedByContactNumber { get; set; }

    public bool IsResolved { get; set; }

    public Guid? RegionId { get; set; }

    public bool IsCallCenterCRMCase { get; set; }

    public string? CompanyContactPersonOther { get; set; }
}

public record UpdateCaseRequest
{
    public Guid? CaseId { get; set; }
    public int? CaseTypeId { get; set; }
    public int? CasePriorityId { get; set; }
    public int? CaseServiceTypeId { get; set; }
    public int? CaseRequestTypeId { get; set; }
    public int? CaseCategoryId { get; set; }
    public int? CaseProblemTypeId { get; set; }
    public string? CaseProblemTypeOther { get; set; }
    public int? CaseProblemReasonId { get; set; }
    public string? CaseProblemReasonOther { get; set; }
    public int? CaseResolutionTypeId { get; set; }
    public string? CaseResolutionTypeOther { get; set; }
    public int? CRMCaseSourceId { get; set; }

    public int? CRMCaseChannelId { get; set; }

    public int? CRMCaseReporterTypeId { get; set; }
    public Guid? CompanyId { get; set; }
    public Guid? CompanyContactPersonId { get; set; }
    public Guid? CompanyAddressId { get; set; }
    public string? CustReferenceNo { get; set; }
    public string? Description { get; set; }
    public string? ProblemDetail { get; set; }
    public Guid? ReferenceCRMCaseId { get; set; }

    public Guid ModifiedBy { get; set; }

    public DateTimeOffset Modified { get; set; }

    public string? CustomerFullName { get; set; } = null!;

    public string? CustomerContactNumber { get; set; } = null!;

    public string? PlayerFullName { get; set; }

    public string? PlayerMSISDNNo { get; set; }

    public string? ReportedByFullName { get; set; }

    public string? ReportedByContactNumber { get; set; }

    public bool IsResolved { get; set; }

    public Guid? RegionId { get; set; }

    public bool IsCallCenterCRMCase { get; set; }

    public string? CompanyContactPersonOther { get; set; }
}

public record DeleteCaseRequest
{
    public Guid? CaseId { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid ModifiedBy { get; set; }

    public DateTimeOffset Modified { get; set; }
}

