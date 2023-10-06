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
        public int? MinStockLevel { get; set; }
        public int? MaxStockLevel { get; set; }
        public int? ReOrderLevel { get; set; }
    }
    public class UpdateInventoryRequest
    {
        public Guid InventoryId { get; set; }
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
        public int? MinStockLevel { get; set; }
        public int? MaxStockLevel { get; set; }
        public int? ReOrderLevel { get; set; }
    }
    public record DeleteInventoryRequest { public Guid InventoryId { get; set; } }

    public record InventoryStatusRequest
    {
        public Guid InventoryId { get; set; }
        public InventoryStatusEnum InventoryStatusId { get; set; }
    }
}
