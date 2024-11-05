using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMCaseAudit
{
    public Guid HistoryId { get; set; }

    public int? VersionId { get; set; }

    public Guid Id { get; set; }

    public int? CRMCaseStatusId { get; set; }

    public int? CRMCaseTypeId { get; set; }

    public int? CRMCasePriorityId { get; set; }

    public int? CRMCaseServiceTypeId { get; set; }

    public int? CRMCaseRequestTypeId { get; set; }

    public int? CRMCaseCategoryId { get; set; }

    public int? CRMCaseProblemTypeId { get; set; }

    public string? CRMCaseProblemTypeOther { get; set; }

    public int? CRMCaseProblemReasonId { get; set; }

    public string? CRMCaseProblemReasonOther { get; set; }

    public int? CRMCaseResolutionTypeId { get; set; }

    public string? CRMCaseResolutionTypeOther { get; set; }

    public Guid? CompanyId { get; set; }

    public Guid? CompanyContactPersonId { get; set; }

    public Guid? CompanyAddressId { get; set; }

    public string ReferenceNo { get; set; } = null!;

    public string? CustReferenceNo { get; set; }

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

    public string? CustomerFullName { get; set; }

    public string? CustomerContactNumber { get; set; }

    public string? PlayerFullName { get; set; }

    public string? PlayerContactNumber { get; set; }

    public string? ReportedByFullName { get; set; }

    public string? ReportedByContactNumber { get; set; }

    public bool IsCompleted { get; set; }

    public Guid? RegionId { get; set; }

    public bool IsCallCenterCRMCase { get; set; }
}
