using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CompanyApprovalHeader
{
    public Guid ApprovalHeaderId { get; set; }

    public virtual ApprovalHeader ApprovalHeader { get; set; } = null!;

    public virtual ICollection<CompanyApproval> CompanyApprovals { get; } = new List<CompanyApproval>();
}
