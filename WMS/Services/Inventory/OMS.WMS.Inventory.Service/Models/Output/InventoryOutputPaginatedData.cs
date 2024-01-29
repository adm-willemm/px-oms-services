using System.Text.Json.Serialization;

namespace OMS.WMS.Inventory.Service.Models.Output
{

    public record InventoryOutputPaginatedData : PageDetails
    {
        public int TotalInventories { get; set; } = 0;

        [JsonPropertyOrder(2)]
        public List<InventoryOutputModel>? InventoryData { get; set; }

    }

    public record InventoryOutputModel 
    {
        public Guid Id { get; set; }
        public bool IsComposite { get; set; } = false;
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
        public bool IsDiscontinued { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset Created { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTimeOffset? Modified { get; set; }
        public Guid? ModifiedBy { get; set; }
        public UOMCategoryOutputModel? UOMCategory { get; set; } 
        //public InventoryClassOutputModel? InventoryClass { get; set; }
        public InventoryStatusOutputModel? InventoryStatus { get; set; }
        //public InventoryTypeOutputModel? InventoryType { get; set; }
        public SupplierOutputModel? Supplier { get; set; }

        public InventoryOutputModel ParentInventory { get; } = new InventoryOutputModel();
        public IList<InventoryOutputModel> ChildInventory { get; } = new List<InventoryOutputModel>();
    }

    public record InventoryStatusOutputModel : BaseOutputModel
    {
    }

}
