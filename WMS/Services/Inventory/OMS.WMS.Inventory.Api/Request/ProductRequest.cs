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
        public bool IsComposite { get => false; }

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
        public bool IsComposite { get => false; }
    }
    public record DeleteProductRequest { public Guid ProductId { get; set; } }

    public record ProductStatusRequest
    {
        public Guid ProductId { get; set; }
        public ProductStatusEnum ProductStatusId { get; set; }
    }

    public record CreateCompositeProductRequest
    {
        public Guid ParentProductId { get; set; }

        public Guid ChildProductId { get; set; }

        public bool IsParent { get => true; }

    }
}
