using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class SupplierDocument
{
    public Guid SupplierId { get; set; }

    public Guid DocumentId { get; set; }

    public Guid ReferenceNo { get; set; }

    public virtual Document Document { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;
}
