using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities.ApprovalEntities;

public partial class ApprovalEvidenceStatusChange
{
    public int Id { get; set; }

    public Guid ApprovalHeaderId { get; set; }

    public Guid ApprovalEvidenceId { get; set; }

    public int ApprovalEvidenceStatusId { get; set; }

    public string Note { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ApprovalEvidence ApprovalEvidence { get; set; } = null!;

    public virtual ApprovalEvidenceStatus ApprovalEvidenceStatus { get; set; } = null!;

    public virtual ApprovalHeader ApprovalHeader { get; set; } = null!;
}
