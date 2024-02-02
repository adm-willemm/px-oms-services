using BuildingBlocks.Domain.Models.Request;

namespace OMS.WMS.Inventory.Service.Models.Input
{
    public record CreateInventoryInputModel : BaseInputModel 
    {
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid WarehouseLocationId { get; set; } 
        public Guid ProductId { get; set; }
        public int UOMId { get; set; }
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
        public bool IsDiscontinued { get => false; }
        public int InventoryStatusId { get => 1; }
        public bool IsDeleted { get => false; }
        public bool IsActive { get => true; }

        public bool IsComposite { get; set; }
    }

    public record UpdateInventoryInputModel : BaseInputModel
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
    }

    public record DeleteInventoryInputModel : BaseInputModel { public Guid InventoryId { get; set; } }

    public record InventoryFiltersInputModel : BasePaginationRequest
    {
        public string? UOMIds { get; set; } 
        public string? InventoryStatusIds { get; set; }  
        public string? Search { get; set; } 
    }

    public record InventoryStatusInputModel : BaseInputModel
    {
        public Guid InventoryId { get; set; } 
        public int InventoryStatusId { get; set; }
    }
}
