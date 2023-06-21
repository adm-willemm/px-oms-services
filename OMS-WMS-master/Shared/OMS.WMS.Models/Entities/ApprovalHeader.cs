using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class ApprovalHeader
{
    public Guid Id { get; set; }

    public Guid? WarehouseId { get; set; }

    public int ApprovalTypeId { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<ApprovalEvidenceStatusChange> ApprovalEvidenceStatusChanges { get; } = new List<ApprovalEvidenceStatusChange>();

    public virtual ICollection<ApprovalEvidence> ApprovalEvidences { get; } = new List<ApprovalEvidence>();

    public virtual ICollection<ApprovalRequiredAuth> ApprovalRequiredAuths { get; } = new List<ApprovalRequiredAuth>();

    public virtual ApprovalType ApprovalType { get; set; } = null!;

    public virtual JobCardApprovalHeader? JobCardApprovalHeader { get; set; }

    public virtual ICollection<PurchaseRequisitionApproval> PurchaseRequisitionApprovals { get; } = new List<PurchaseRequisitionApproval>();

    public virtual ICollection<StockTakeApproval> StockTakeApprovals { get; } = new List<StockTakeApproval>();

    public virtual StockTicketApprovalHeader? StockTicketApprovalHeader { get; set; }

    public virtual Warehouse? Warehouse { get; set; }
}
