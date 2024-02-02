namespace OMS.WMS.Inventory.Data.Filters
{
    public class InventoryFilter
    {
        public Guid? Id { get; set; }
        public Guid? WarehouseId { get; set; }
        public string? WarehouseDescription { get; set; }
        public string? ProductDescription { get; set; }
        public Guid? ProductId { get; set; }
        public bool? IsDiscontinued { get; set; }
        public bool? IsActive { get; set; }

        public string SerialNumber { get; set; } = "";
        public string PONumber { get; set; } = "";
        public string InvoiceNumber { get; set; } = "";
        public string Notes { get; set; } = "";

        public int[] InventoryStatusId { get; set; } = new int[0] { };
        public DateTimeOffset?[] DatePurchased { get; set; } = new DateTimeOffset?[0] { };
        public float[] InvoiceAmount { get; set; } = new float[0] { };
        public float[] UnitPrice { get; set; } = new float[0] { };

        public bool? IsComposite { get; set; }

        public bool MustApplyFilter()
            => Id.HasValue && (Id.Value != Guid.Empty) ||
                    (WarehouseId.HasValue && (WarehouseId.Value != Guid.Empty)) ||
                    (ProductId.HasValue && (ProductId.Value != Guid.Empty)) ||
                    IsDiscontinued.HasValue || IsActive.HasValue || IsComposite.HasValue ||
                    (InventoryStatusId != null && InventoryStatusId.Length >= 1 && this.InventoryStatusId.All(e => e != 0)) ||
                    (DatePurchased != null && DatePurchased.Length >= 1) ||
                    (InvoiceAmount != null && InvoiceAmount.Length >= 1 && this.InvoiceAmount.All(e => e != 0)) ||
                    (UnitPrice != null && UnitPrice.Length >= 1 && this.UnitPrice.All(e => e != 0)) ||
                    !string.IsNullOrEmpty(SerialNumber) ||
                    !string.IsNullOrEmpty(PONumber) ||
                    !string.IsNullOrEmpty(InvoiceNumber) ||
                    !string.IsNullOrEmpty(WarehouseDescription) ||
                    !string.IsNullOrEmpty(ProductDescription) ||
                    !string.IsNullOrEmpty(Notes);
    }
}