using System;
using System.Collections.Generic;
using BuildingBlocks.Domain.Entities.UtilitiesEntities.BarcodeEntities;

namespace BuildingBlocks.Domain.Entities.UtilitiesEntities.DocumentEntities;

public partial class DocumentBarcode
{
    public Guid DocumentId { get; set; }

    public Guid BarcodeId { get; set; }

    public virtual Barcode Barcode { get; set; } = null!;

    public virtual Document Document { get; set; } = null!;
}
