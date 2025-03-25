using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Product
{
    public Guid Id { get; set; }

    public Guid? ParentProductId { get; set; }

    public Guid SupplierId { get; set; }

    public int ProductClassId { get; set; }

    public int ProductStatusId { get; set; }

    public int ProductTypeId { get; set; }

    public int ProductCategoryId { get; set; }

    public Guid? ManufacturerId { get; set; }

    public bool IsComposite { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public double UnitPrice { get; set; }

    public int CurrencyId { get; set; }

    public bool EnforceUniqueness { get; set; }

    public bool IsDiscontinued { get; set; }

    public int? mig_prod_id { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public bool IsAsset { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public string? ExternalCode { get; set; }

    public virtual Currency Currency { get; set; } = null!;

    public virtual ICollection<Inventory> Inventories { get; } = new List<Inventory>();

    public virtual ICollection<Product> InverseParentProduct { get; } = new List<Product>();

    public virtual Manufacturer? Manufacturer { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; } = new List<OrderItem>();

    public virtual Product? ParentProduct { get; set; }

    public virtual ProductCategory ProductCategory { get; set; } = null!;

    public virtual ProductClass ProductClass { get; set; } = null!;

    public virtual ProductStatus ProductStatus { get; set; } = null!;

    public virtual ProductType ProductType { get; set; } = null!;

    public virtual ICollection<StockAuditItem> StockAuditItems { get; } = new List<StockAuditItem>();

    public virtual Supplier Supplier { get; set; } = null!;

    public virtual ICollection<Barcode> Barcodes { get; } = new List<Barcode>();

    public virtual ICollection<Product> ChildProducts { get; } = new List<Product>();

    public virtual ICollection<Product> ParentProducts { get; } = new List<Product>();

    public virtual ICollection<Photo> Photos { get; } = new List<Photo>();
}
