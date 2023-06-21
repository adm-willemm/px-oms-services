using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class WarehouseDocument
{
    public Guid WarehouseId { get; set; }

    public Guid DocumentId { get; set; }

    public Guid ReferenceNo { get; set; }

    public virtual Document Document { get; set; } = null!;

    public virtual Warehouse DocumentNavigation { get; set; } = null!;
}
