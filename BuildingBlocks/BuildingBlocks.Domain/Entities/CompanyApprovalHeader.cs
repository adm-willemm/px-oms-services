using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CompanyApprovalHeader
{
    public Guid CompanyApprovalHeaderId { get; set; }

    public Guid ApprovalId { get; set; }

    public Guid CompanyId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Approval Approval { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<CompanyApprovalEvidence> CompanyApprovalEvidences { get; } = new List<CompanyApprovalEvidence>();
}
