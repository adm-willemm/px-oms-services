using BuildingBlocks.Domain.Entities.InventoryEntities;
using BuildingBlocks.Domain.Entities.UtilitiesEntities.DocumentEntities;
using BuildingBlocks.Domain.Entities.WareHouseEntities;

namespace BuildingBlocks.Domain.Entities.UtilitiesEntities.BarcodeEntities;

public partial class Barcode
{
    public Guid Id { get; set; }

    public int BarcodeTypeId { get; set; }

    public string Value { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual BarcodeType BarcodeType { get; set; } = null!;

    public virtual ICollection<DocumentBarcode> DocumentBarcodes { get; } = new List<DocumentBarcode>();

    public virtual ICollection<InventoryBarcode> InventoryBarcodes { get; } = new List<InventoryBarcode>();

    public virtual ICollection<WarehouseBarcode> WarehouseBarcodes { get; } = new List<WarehouseBarcode>();

    public virtual ICollection<WarehouseLocationBarcode> WarehouseLocationBarcodes { get; } = new List<WarehouseLocationBarcode>();

    public virtual ICollection<Photo> Photos { get; } = new List<Photo>();

    public virtual ICollection<Product> Products { get; } = new List<Product>();
}
