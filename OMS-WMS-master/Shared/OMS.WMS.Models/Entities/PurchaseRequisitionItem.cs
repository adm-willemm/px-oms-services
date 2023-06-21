using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class PurchaseRequisitionItem
{
    public Guid Id { get; set; }

    public Guid PurchaseRequisitionId { get; set; }

    public Guid ProductId { get; set; }

    public int PurchaseRequisitionStatusId { get; set; }

    public string? SKU { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public double UnitPrice { get; set; }

    public string CurrencyCode { get; set; } = null!;

    public int UOMId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual PurchaseRequisition PurchaseRequisition { get; set; } = null!;

    public virtual PurchaseRequisitionStatus PurchaseRequisitionStatus { get; set; } = null!;

    public virtual UOM UOM { get; set; } = null!;
}
