using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class CRMCase
{
    public Guid Id { get; set; }

    public int CRMCaseTypeId { get; set; }

    public int CRMCasePriorityId { get; set; }

    public int CRMCaseSourceId { get; set; }

    public int CRMCaseProblemTypeId { get; set; }

    public int CRMCaseStatusId { get; set; }

    public Guid? RetailerId { get; set; }

    public string ReferenceNo { get; set; } = null!;

    public string Description { get; set; } = null!;

    public Guid? ReferenceCRMCaseId { get; set; }

    public int CurrentStatusId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual CRMCaseAssignedToTeam? CRMCaseAssignedToTeam { get; set; }

    public virtual CRMCaseAssignedToUser? CRMCaseAssignedToUser { get; set; }

    public virtual ICollection<CRMCaseDocument> CRMCaseDocuments { get; } = new List<CRMCaseDocument>();

    public virtual ICollection<CRMCaseNote> CRMCaseNotes { get; } = new List<CRMCaseNote>();

    public virtual CRMCasePriority CRMCasePriority { get; set; } = null!;

    public virtual CRMCaseProblemType CRMCaseProblemType { get; set; } = null!;

    public virtual CRMCaseSource CRMCaseSource { get; set; } = null!;

    public virtual CRMCaseStatus CRMCaseStatus { get; set; } = null!;

    public virtual ICollection<CRMCaseStatusChange> CRMCaseStatusChanges { get; } = new List<CRMCaseStatusChange>();

    public virtual CRMCaseType CRMCaseType { get; set; } = null!;

    public virtual ICollection<JobCard> JobCards { get; } = new List<JobCard>();

    public virtual Retailer? Retailer { get; set; }
}
