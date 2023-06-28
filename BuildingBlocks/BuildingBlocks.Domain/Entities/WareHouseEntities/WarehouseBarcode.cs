using BuildingBlocks.Domain.Entities.UtilitiesEntities.BarcodeEntities;
using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities.WareHouseEntities;

public partial class WarehouseBarcode
{
    public Guid WarehouseId { get; set; }

    public Guid BarcodeId { get; set; }

    public Guid ReferenceNo { get; set; }

    public virtual Barcode Barcode { get; set; } = null!;

    public virtual WareHouse Warehouse { get; set; } = null!;
}
