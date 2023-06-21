using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class Product
{
    public Guid Id { get; set; }

    public Guid ManufacturerId { get; set; }

    public Guid SupplierId { get; set; }

    public int ProductClassId { get; set; }

    public int ProductCategoryId { get; set; }

    public int ProductStatusId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public double UnitPrice { get; set; }

    public string CurrencyCode { get; set; } = null!;

    public bool EnforceUniqueness { get; set; }

    public bool IsDiscontinued { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<Inventory> Inventories { get; } = new List<Inventory>();

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual ProductCategory ProductCategory { get; set; } = null!;

    public virtual ProductClass ProductClass { get; set; } = null!;

    public virtual ProductStatus ProductStatus { get; set; } = null!;

    public virtual ICollection<PurchaseRequisitionItem> PurchaseRequisitionItems { get; } = new List<PurchaseRequisitionItem>();

    public virtual ICollection<StockRequestItem> StockRequestItems { get; } = new List<StockRequestItem>();

    public virtual Supplier Supplier { get; set; } = null!;

    public virtual ICollection<Barcode> Barcodes { get; } = new List<Barcode>();

    public virtual ICollection<Photo> Photos { get; } = new List<Photo>();
}
