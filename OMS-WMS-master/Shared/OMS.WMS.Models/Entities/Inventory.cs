using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class Inventory
{
    public Guid Id { get; set; }

    public Guid WarehouseId { get; set; }

    public Guid WarehouseLocationId { get; set; }

    public Guid ProductId { get; set; }

    public int UOMId { get; set; }

    public int InventoryStatusId { get; set; }

    public string SerialNumber { get; set; } = null!;

    public int QtyOnHand { get; set; }

    public int MinStockLevel { get; set; }

    public int MaxStockLevel { get; set; }

    public int ReOrderLevel { get; set; }

    public DateTimeOffset? DateReceived { get; set; }

    public DateTimeOffset? DateIssued { get; set; }

    public string? Notes { get; set; }

    public bool IsDiscontinued { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual InventoryBarcode? InventoryBarcode { get; set; }

    public virtual InventoryStatus InventoryStatus { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual ICollection<StockAdjustmentItem> StockAdjustmentItems { get; } = new List<StockAdjustmentItem>();

    public virtual ICollection<StockTakeItem> StockTakeItems { get; } = new List<StockTakeItem>();

    public virtual ICollection<StockTicketItem> StockTicketItems { get; } = new List<StockTicketItem>();

    public virtual UOM UOM { get; set; } = null!;

    public virtual Warehouse Warehouse { get; set; } = null!;

    public virtual WarehouseLocation WarehouseLocation { get; set; } = null!;

    public virtual ICollection<Photo> Photos { get; } = new List<Photo>();
}
