using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Inventory.Api.Request
{
    public record CreateProductRequest  
    {
        public Guid? ManufacturerId { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? CurrencyCode { get; set; }
        public bool EnforceUniqueness { get; set; }
        public Guid SupplierId { get; set; }
        public int ProductClassId { get; set; }
        public int ProductTypeId { get; set; }
        public int ProductCategoryId { get; set; }
        public double UnitPrice { get; set; }
    }
    public class UpdateProductRequest  
    {
        public Guid ProductId { get; set; }
        public Guid? ManufacturerId { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? CurrencyCode { get; set; }
        public bool? EnforceUniqueness { get; set; }
        public Guid? SupplierId { get; set; }
        public int? ProductClassId { get; set; }
        public int? ProductTypeId { get; set; }
        public int? ProductCategoryId { get; set; }
        public double? UnitPrice { get; set; }
    }  
    public record DeleteProductRequest { public Guid ProductId { get; set; } }

    public record ProductStatusRequest
    { 
        public Guid ProductId { get; set; }
        public ProductStatusEnum ProductStatusId { get; set; } 
    }
}
