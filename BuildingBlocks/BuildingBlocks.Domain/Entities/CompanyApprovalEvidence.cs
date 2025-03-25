using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CompanyApprovalEvidence
{
    public Guid Id { get; set; }

    public Guid CompanyApprovalHeaderId { get; set; }

    public string ActionRequestUrl { get; set; } = null!;

    public Guid PersonId { get; set; }

    public string Note { get; set; } = null!;

    public int ApprovalEvidenceStatusId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public string? CompanyApprovalEntityCode { get; set; }

    public string? EntityReferenceId { get; set; }

    public int EntityVersionId { get; set; }

    public int CompanyVersionId { get; set; }

    public virtual ApprovalEvidenceStatus ApprovalEvidenceStatus { get; set; } = null!;

    public virtual ICollection<CompanyApprovalEvidenceStatusChange> CompanyApprovalEvidenceStatusChanges { get; } = new List<CompanyApprovalEvidenceStatusChange>();

    public virtual CompanyApprovalHeader CompanyApprovalHeader { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;
}
