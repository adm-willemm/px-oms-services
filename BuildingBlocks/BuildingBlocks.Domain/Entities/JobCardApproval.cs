using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class JobCardApproval
{
    public Guid ApprovalHeaderId { get; set; }

    public Guid ApprovalEvidenceId { get; set; }

    public Guid JobCardId { get; set; }

    public virtual JobCardApprovalHeader ApprovalHeader { get; set; } = null!;

    public virtual JobCard JobCard { get; set; } = null!;
}
