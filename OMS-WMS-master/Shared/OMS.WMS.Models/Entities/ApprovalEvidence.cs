using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class ApprovalEvidence
{
    public Guid Id { get; set; }

    public Guid ApprovalHeaderId { get; set; }

    public Guid ApprovalRequiredAuthId { get; set; }

    public int ApprovalEvidenceStatusId { get; set; }

    public string ActionRequestUrl { get; set; } = null!;

    public string DigitalSignature { get; set; } = null!;

    public string? Note { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ApprovalEvidenceStatus ApprovalEvidenceStatus { get; set; } = null!;

    public virtual ICollection<ApprovalEvidenceStatusChange> ApprovalEvidenceStatusChanges { get; } = new List<ApprovalEvidenceStatusChange>();

    public virtual ApprovalHeader ApprovalHeader { get; set; } = null!;

    public virtual ApprovalRequiredAuth ApprovalRequiredAuth { get; set; } = null!;

    public virtual ICollection<JobCardApproval> JobCardApprovals { get; } = new List<JobCardApproval>();

    public virtual ICollection<PurchaseRequisitionApproval> PurchaseRequisitionApprovals { get; } = new List<PurchaseRequisitionApproval>();

    public virtual ICollection<StockTakeApproval> StockTakeApprovals { get; } = new List<StockTakeApproval>();

    public virtual ICollection<StockTicketApproval> StockTicketApprovals { get; } = new List<StockTicketApproval>();
}
