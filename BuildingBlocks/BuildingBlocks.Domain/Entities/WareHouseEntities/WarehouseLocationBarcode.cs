using BuildingBlocks.Domain.Entities.UtilitiesEntities.BarcodeEntities;

namespace BuildingBlocks.Domain.Entities.WareHouseEntities;

public partial class WarehouseLocationBarcode
{
    public Guid WarehouseLocationId { get; set; }

    public Guid BarcodeId { get; set; }

    public virtual Barcode Barcode { get; set; } = null!;

    public virtual WarehouseLocation WarehouseLocation { get; set; } = null!;
}
