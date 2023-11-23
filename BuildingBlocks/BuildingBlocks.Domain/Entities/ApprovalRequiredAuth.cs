using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class ApprovalRequiredAuth
{
    public Guid Id { get; set; }

    public Guid ApprovalHeaderId { get; set; }

    public Guid PersonId { get; set; }

    public int Weight { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<ApprovalEvidence> ApprovalEvidences { get; } = new List<ApprovalEvidence>();

    public virtual ApprovalHeader ApprovalHeader { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;
}
