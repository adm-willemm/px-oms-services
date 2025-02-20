using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMCase
{
    public Guid Id { get; set; }

    public int? CRMCaseStatusId { get; set; }

    public int? CRMCaseTypeId { get; set; }

    public int? CRMCasePriorityId { get; set; }

    public int? CRMCaseServiceTypeId { get; set; }

    public int? CRMCaseRequestTypeId { get; set; }

    public string? CRMCaseRequestTypeOther { get; set; }

    public int? CRMCaseCategoryId { get; set; }

    public int? CRMCaseProblemTypeId { get; set; }

    public string? CRMCaseProblemTypeOther { get; set; }

    public int? CRMCaseProblemReasonId { get; set; }

    public string? CRMCaseProblemReasonOther { get; set; }

    public int? CRMCaseResolutionTypeId { get; set; }

    public string? CRMCaseResolutionTypeOther { get; set; }

    public int? CRMCaseSourceId { get; set; }

    public int? CRMCaseChannelId { get; set; }

    public int? CRMCaseReporterTypeId { get; set; }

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

    public string? PlayerMSISDNNo { get; set; }

    public string? ReportedByFullName { get; set; }

    public string? ReportedByContactNumber { get; set; }

    public bool IsResolved { get; set; }

    public Guid? RegionId { get; set; }

    public bool IsCallCenterCRMCase { get; set; }

    public bool IsCompleted { get; set; }

    public string? CompanyContactPersonOther { get; set; }

    public virtual CRMCaseAssignedToTeam? CRMCaseAssignedToTeam { get; set; }

    public virtual CRMCaseAssignedToUser? CRMCaseAssignedToUser { get; set; }

    public virtual CRMCaseCategory? CRMCaseCategory { get; set; }

    public virtual CRMCaseChannel? CRMCaseChannel { get; set; }

    public virtual ICollection<CRMCaseDocument> CRMCaseDocuments { get; } = new List<CRMCaseDocument>();

    public virtual ICollection<CRMCaseNote> CRMCaseNotes { get; } = new List<CRMCaseNote>();

    public virtual CRMCasePriority? CRMCasePriority { get; set; }

    public virtual CRMCaseProblemReason? CRMCaseProblemReason { get; set; }

    public virtual CRMCaseProblemType? CRMCaseProblemType { get; set; }

    public virtual CRMCaseReporterType? CRMCaseReporterType { get; set; }

    public virtual CRMCaseRequestType? CRMCaseRequestType { get; set; }

    public virtual CRMCaseResolutionType? CRMCaseResolutionType { get; set; }

    public virtual CRMCaseServiceType? CRMCaseServiceType { get; set; }

    public virtual CRMCaseSource? CRMCaseSource { get; set; }

    public virtual CRMCaseStatus? CRMCaseStatus { get; set; }

    public virtual ICollection<CRMCaseStatusChange> CRMCaseStatusChanges { get; } = new List<CRMCaseStatusChange>();

    public virtual CRMCaseType? CRMCaseType { get; set; }

    public virtual Company? Company { get; set; }

    public virtual Address? CompanyAddress { get; set; }

    public virtual Person? CompanyContactPerson { get; set; }

    public virtual ICollection<JobCard> JobCards { get; } = new List<JobCard>();

    public virtual Region? Region { get; set; }
}
