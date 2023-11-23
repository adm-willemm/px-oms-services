using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class DocumentBarcode
{
    public Guid DocumentId { get; set; }

    public Guid BarcodeId { get; set; }

    public virtual Barcode Barcode { get; set; } = null!;

    public virtual Document Document { get; set; } = null!;
}
