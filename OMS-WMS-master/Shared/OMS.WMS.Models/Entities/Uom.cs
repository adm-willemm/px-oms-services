using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class UOM
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<Inventory> Inventories { get; } = new List<Inventory>();

    public virtual ICollection<PurchaseRequisitionItem> PurchaseRequisitionItems { get; } = new List<PurchaseRequisitionItem>();
}
