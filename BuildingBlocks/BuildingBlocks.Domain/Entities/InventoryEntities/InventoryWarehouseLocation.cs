using BuildingBlocks.Domain.Entities.WareHouseEntities;
using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities.InventoryEntities;

public partial class InventoryWarehouseLocation
{
    public Guid InventoryId { get; set; }

    public Guid WarehouseLocationId { get; set; }

    public int Qty { get; set; }

    public virtual Inventory Inventory { get; set; } = null!;

    public virtual WarehouseLocation WarehouseLocation { get; set; } = null!;
}
