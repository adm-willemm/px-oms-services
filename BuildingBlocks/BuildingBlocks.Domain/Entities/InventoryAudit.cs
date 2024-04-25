using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class InventoryAudit
{
    public Guid HistoryId { get; set; }

    public int? VersionId { get; set; }

    public Guid Id { get; set; }

    public Guid? ParentId { get; set; }

    public Guid WarehouseId { get; set; }

    public Guid WarehouseLocationId { get; set; }

    public Guid ProductId { get; set; }

    public bool IsComposite { get; set; }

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

    public string? Extended1 { get; set; }

    public string? Extended2 { get; set; }

    public string? Extended3 { get; set; }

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
}
