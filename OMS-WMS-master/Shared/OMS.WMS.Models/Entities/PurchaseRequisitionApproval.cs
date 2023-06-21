using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class PurchaseRequisitionApproval
{
    public Guid ApprovalHeaderId { get; set; }

    public Guid ApprovalEvidenceId { get; set; }

    public Guid PurchaseRequisitionId { get; set; }

    public virtual ApprovalEvidence ApprovalEvidence { get; set; } = null!;

    public virtual ApprovalHeader ApprovalHeader { get; set; } = null!;

    public virtual PurchaseRequisition PurchaseRequisition { get; set; } = null!;
}
