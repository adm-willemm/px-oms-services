using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities.CaseEntities;

public partial class CRMCase
{
    public Guid Id { get; set; }

    public int CRMServiceTypeId { get; set; }

    public int CRMRequestTypeId { get; set; }

    public int? CRMCaseCategoryId { get; set; }

    public int? CRMServiceCaseItemId { get; set; }

    public int CRMCaseStatusId { get; set; }

    public Guid? CompanyId { get; set; }

    public string ReferenceNo { get; set; } = null!;

    public string Description { get; set; } = null!;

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

    public virtual CRMCaseAssignedToTeam? CRMCaseAssignedToTeam { get; set; }

    public virtual CRMCaseAssignedToUser? CRMCaseAssignedToUser { get; set; }

    public virtual CRMCaseCategory? CRMCaseCategory { get; set; }

    public virtual ICollection<CRMCaseDocument> CRMCaseDocuments { get; } = new List<CRMCaseDocument>();

    public virtual ICollection<CRMCaseNote> CRMCaseNotes { get; } = new List<CRMCaseNote>();

    public virtual CRMCaseStatus CRMCaseStatus { get; set; } = null!;

    public virtual ICollection<CRMCaseStatusChange> CRMCaseStatusChanges { get; } = new List<CRMCaseStatusChange>();

    public virtual CRMRequestType CRMRequestType { get; set; } = null!;

    public virtual CRMServiceCaseItem? CRMServiceCaseItem { get; set; }

    public virtual CRMServiceType CRMServiceType { get; set; } = null!;

    public virtual Company? Company { get; set; }

    public virtual ICollection<JobCard> JobCards { get; } = new List<JobCard>();
}
