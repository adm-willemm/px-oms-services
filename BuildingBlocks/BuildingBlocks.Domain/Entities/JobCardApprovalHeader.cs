using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class JobCardApprovalHeader
{
    public Guid ApprovalHeaderId { get; set; }

    public virtual ApprovalHeader ApprovalHeader { get; set; } = null!;

    public virtual ICollection<JobCardApproval> JobCardApprovals { get; } = new List<JobCardApproval>();
}
