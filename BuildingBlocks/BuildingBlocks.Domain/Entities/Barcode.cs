namespace BuildingBlocks.Domain.Entities;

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

    public virtual ICollection<DocumentBarcode> DocumentBarcodes { get; set; } = new List<DocumentBarcode>();

    public virtual ICollection<InventoryBarcode> InventoryBarcodes { get; set; } = new List<InventoryBarcode>();

    public virtual ICollection<WarehouseBarcode> WarehouseBarcodes { get; set; } = new List<WarehouseBarcode>();

    public virtual ICollection<WarehouseLocationBarcode> WarehouseLocationBarcodes { get; set; } = new List<WarehouseLocationBarcode>();

    public virtual ICollection<Photo> Photos { get; set; } = new List<Photo>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
