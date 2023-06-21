using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class PurchaseRequisition
{
    public Guid Id { get; set; }

    public Guid SupplierId { get; set; }

    public int PurchaseRequisitionStatusId { get; set; }

    public DateTimeOffset RequestDate { get; set; }

    public Guid RequestorId { get; set; }

    public string Notes { get; set; } = null!;

    public int RequestStatusId { get; set; }

    public int RequestReasonId { get; set; }

    public int RequestReasonOther { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<PurchaseRequisitionApproval> PurchaseRequisitionApprovals { get; } = new List<PurchaseRequisitionApproval>();

    public virtual ICollection<PurchaseRequisitionItem> PurchaseRequisitionItems { get; } = new List<PurchaseRequisitionItem>();

    public virtual PurchaseRequisitionStatus PurchaseRequisitionStatus { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;
}
