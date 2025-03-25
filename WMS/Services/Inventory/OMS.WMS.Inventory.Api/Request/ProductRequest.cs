using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Inventory.Api.Request
{
    public record CreateProductRequest
    {
        public string? Code { get; set; }
        public string? Description { get; set; }
        public int? CurrencyId { get; set; }
        public bool EnforceUniqueness { get; set; }
        public Guid SupplierId { get; set; }
        public int ProductClassId { get; set; }
        public int ProductTypeId { get; set; }
        public int ProductCategoryId { get; set; }
        public double UnitPrice { get; set; }
        public bool IsComposite { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTimeOffset Created { get; set; }

        public Guid ModifiedBy { get; set; }

        public DateTimeOffset Modified { get; set; }

        public bool IsAsset { get; set; }

    }
    public class UpdateProductRequest
    {
        public Guid ProductId { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public int? CurrencyId { get; set; }
        public bool? EnforceUniqueness { get; set; }
        public Guid? SupplierId { get; set; }
        public int? ProductClassId { get; set; }
        public int? ProductTypeId { get; set; }
        public int? ProductCategoryId { get; set; }
        public double? UnitPrice { get; set; }
        public bool IsComposite { get; set; }

        public Guid ModifiedBy { get; set; }

        public DateTimeOffset Modified { get; set; }

        public bool IsAsset { get; set; }
    }
    public record DeleteProductRequest { public Guid ProductId { get; set; } }

    public record ProductStatusRequest
    {
        public Guid ProductId { get; set; }
        public ProductStatusEnum ProductStatusId { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTimeOffset Created { get; set; }

        public Guid ModifiedBy { get; set; }

        public DateTimeOffset Modified { get; set; }
    }

    public record CreateCompositeProductRequest
    {
        public Guid ParentProductId { get; set; }

        public Guid ChildProductId { get; set; }

        public bool IsParent { get; set; }

    }
}
