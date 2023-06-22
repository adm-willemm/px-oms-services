using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class InventoryWarehouseLocation
{
    public Guid InventoryId { get; set; }

    public Guid WarehouseLocationId { get; set; }

    public int Qty { get; set; }

    public virtual Inventory Inventory { get; set; } = null!;

    public virtual WarehouseLocation WarehouseLocation { get; set; } = null!;
}
