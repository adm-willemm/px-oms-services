using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class JobCardApproval
{
    public Guid ApprovalHeaderId { get; set; }

    public Guid ApprovalEvidenceId { get; set; }

    public Guid JobCardId { get; set; }

    public virtual ApprovalEvidence ApprovalEvidence { get; set; } = null!;

    public virtual JobCardApprovalHeader ApprovalHeader { get; set; } = null!;

    public virtual JobCard JobCard { get; set; } = null!;
}
