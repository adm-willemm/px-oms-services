using BuildingBlocks.Domain.Models.Request;
using System.Text.Json.Serialization;

namespace OMS.WMS.Inventory.Service.Models.Input
{
    public record CreateProductInputModel : BaseInputModel
    {
        public Guid SupplierId { get; set; }
        public int ProductClassId { get; set; }
        public int ProductTypeId { get; set; }
        public int ProductCategoryId { get; set; }
        public double UnitPrice { get; set; }
        public Guid? ManufacturerId { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? CurrencyId { get; set; }
        public bool? EnforceUniqueness { get; set; } = false;
        public bool IsDiscontinued { get => false; }
        public int ProductStatusId { get => 1; }
        public bool IsDeleted { get => false; }
        public bool IsActive { get => true; }
        public bool IsComposite { get; set; }
        public bool IsAsset { get; set; }
    }

    public record UpdateProductInputModel : BaseInputModel
    {
        public Guid ProductId { get; set; }
        public Guid? SupplierId { get; set; }
        public int? ProductClassId { get; set; }
        public int? ProductTypeId { get; set; }
        public int? ProductCategoryId { get; set; }
        public double? UnitPrice { get; set; }
        public Guid? ManufacturerId { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? CurrencyId{ get; set; }
        public bool? EnforceUniqueness { get; set; } = false;
        public virtual Manufacturer? Manufacturer { get; set; }

        public virtual ProductCategory ProductCategory { get; set; } = null!;

        public virtual ProductClass ProductClass { get; set; } = null!;

        public virtual ProductStatus ProductStatus { get; set; } = null!;

        public virtual ProductType ProductType { get; set; } = null!;

        public virtual Supplier Supplier { get; set; } = null!;

        public bool IsComposite { get; set; }
        public bool IsAsset { get; set; }

    }

    public record DeleteProductInputModel : BaseInputModel { public Guid ProductId { get; set; } }

    public record ProductsFiltersInputModel : BasePaginationRequest
    {
        public string? ProductStatusIds { get; set; } 
        public string? ProductClassIds { get; set; }  
        public string? CategoryIds { get; set; }
        public string? ProductTypeIds { get; set; }
        public string? Search { get; set; }
    }

    public record ProductStatusInputModel : BaseInputModel
    {
        public Guid ProductId { get; set; }
        public int ProductStatusId { get; set; }
    }

    public class CreateProductOrderInputModel
    {       
        public int RetailerId { get; set; }
        public string TellerId { get; set; }
        public string TerminalId { get; set; }
        public string Comments { get; set; }

        [JsonIgnore]
        OrderStatusInputModel OrderStatus { get; set; }
        [JsonIgnore]
        IList<OrderItemInputModel> Items { get; set; }
    }
}
