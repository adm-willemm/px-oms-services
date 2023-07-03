using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class InventoryBarcode
{
    public Guid InventoryId { get; set; }

    public Guid BarcodeId { get; set; }

    public virtual Barcode Barcode { get; set; } = null!;

    public virtual Inventory Inventory { get; set; } = null!;
}
