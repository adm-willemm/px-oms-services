using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Inventory.Api.Request
{
    public record CreateInventoryRequest 
    {
        public Guid? ParentId { get; set; }
        public Guid? WarehouseId { get; set; }
        public Guid? WarehouseLocationId { get; set; }
        public Guid? ProductId { get; set; }
        public int? UOMId { get; set; }
        public string? SerialNumber { get; set; } = null!;
        public DateTimeOffset? DatePurchased { get; set; }
        public string? PONumber { get; set; }
        public string? InvoiceNumber { get; set; } = null!;
        public double? InvoiceAmount { get; set; }
        public double? UnitPrice { get; set; }
        public int? QtyOnHand { get; set; }
        public string? Notes { get; set; }
        public string? Extended1 { get; set; }
        public string? Extended2 { get; set; }
        public string? Extended3 { get; set; }

        public int? MinStockLevel { get; set; }
        public int? MaxStockLevel { get; set; }
        public int? ReOrderLevel { get; set; }

        public bool IsComposite { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTimeOffset Created { get; set; }

        public Guid ModifiedBy { get; set; }

        public DateTimeOffset Modified { get; set; }
    }
    public class UpdateInventoryRequest
    {
        public Guid InventoryId { get; set; }
        public Guid? ParentId { get; set; }
        public Guid? WarehouseId { get; set; }
        public Guid? WarehouseLocationId { get; set; }
        public Guid? ProductId { get; set; }
        public int? UOMId { get; set; }
        public int? InventoryStatusId { get; set; }
        public string? SerialNumber { get; set; }
        public DateTimeOffset? DatePurchased { get; set; }
        public string? PONumber { get; set; }
        public string? InvoiceNumber { get; set; }
        public double? InvoiceAmount { get; set; }
        public double? UnitPrice { get; set; }
        public int? QtyOnHand { get; set; }
        public string? Notes { get; set; }
        public int? MinStockLevel { get; set; }
        public int? MaxStockLevel { get; set; }
        public int? ReOrderLevel { get; set; }

        public bool IsComposite { get; set; }

        public Guid ModifiedBy { get; set; }

        public DateTimeOffset Modified { get; set; }
    }
    public record DeleteInventoryRequest { 
        public Guid InventoryId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTimeOffset Created { get; set; }

        public Guid ModifiedBy { get; set; }

        public DateTimeOffset Modified { get; set; }
    }

    public record CreateCompositeInventoryRequest
    {
        public Guid ParentProductId { get; set; }

        public Guid ChildProductId { get; set; }

        public bool IsParent { get; set; }

    }

}
