using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class ApprovalRequiredAuth
{
    public Guid Id { get; set; }

    public Guid ApprovalHeaderId { get; set; }

    public Guid UserId { get; set; }

    public int Weight { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<ApprovalEvidence> ApprovalEvidences { get; } = new List<ApprovalEvidence>();

    public virtual ApprovalHeader ApprovalHeader { get; set; } = null!;
}
