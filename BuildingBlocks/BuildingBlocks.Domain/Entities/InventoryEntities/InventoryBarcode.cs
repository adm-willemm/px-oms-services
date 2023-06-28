using BuildingBlocks.Domain.Entities.UtilitiesEntities.BarcodeEntities;
using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities.InventoryEntities;

public partial class InventoryBarcode
{
    public Guid InventoryId { get; set; }

    public Guid BarcodeId { get; set; }

    public virtual Barcode Barcode { get; set; } = null!;

    public virtual Inventory Inventory { get; set; } = null!;
}
