using BuildingBlocks.Domain.Entities.RetailerEntities;
using BuildingBlocks.Domain.Entities.StockTicketEntities;
using BuildingBlocks.Domain.Entities.WareHouseEntities;

namespace BuildingBlocks.Domain.Entities.InventoryEntities;

public partial class Inventory
{
    public Guid Id { get; set; }

    public Guid? ParentId { get; set; }

    public Guid WarehouseId { get; set; }

    public Guid WarehouseLocationId { get; set; }

    public Guid ProductId { get; set; }

    public int UOMId { get; set; }

    public int InventoryStatusId { get; set; }

    public string SerialNumber { get; set; } = null!;

    public DateTimeOffset? DatePurchased { get; set; }

    public string? PONumber { get; set; }

    public string InvoiceNumber { get; set; } = null!;

    public double InvoiceAmount { get; set; }

    public double UnitPrice { get; set; }

    public int QtyOnHand { get; set; }

    public string? Notes { get; set; }

    public int MinStockLevel { get; set; }

    public int MaxStockLevel { get; set; }

    public int ReOrderLevel { get; set; }

    public bool IsDiscontinued { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual InventoryBarcode? InventoryBarcode { get; set; }

    public virtual InventoryStatus InventoryStatus { get; set; } = null!;

    public virtual ICollection<InventoryWarehouseLocation> InventoryWarehouseLocations { get; } = new List<InventoryWarehouseLocation>();

    public virtual ICollection<Inventory> InverseParent { get; } = new List<Inventory>();

    public virtual Inventory? Parent { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual ICollection<RetailerTerminal> RetailerTerminals { get; } = new List<RetailerTerminal>();

    public virtual ICollection<StockAdjustmentItem> StockAdjustmentItems { get; } = new List<StockAdjustmentItem>();

    public virtual ICollection<StockTakeItem> StockTakeItems { get; } = new List<StockTakeItem>();

    public virtual ICollection<StockTicketItem> StockTicketItems { get; } = new List<StockTicketItem>();

    public virtual UOM UOM { get; set; } = null!;

    public virtual WareHouse Warehouse { get; set; } = null!;

    public virtual WarehouseLocation WarehouseLocation { get; set; } = null!;

    public virtual ICollection<Photo> Photos { get; } = new List<Photo>();
}
