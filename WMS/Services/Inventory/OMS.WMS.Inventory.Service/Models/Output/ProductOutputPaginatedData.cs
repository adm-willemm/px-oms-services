using System.Text.Json;
using System.Text.Json.Serialization;

namespace OMS.WMS.Inventory.Service.Models.Output
{

    public record ProductOutputPaginatedData : PageDetails
    {
        public int TotalProducts { get; set; } = 0; 

        [JsonPropertyOrder(2)]
        public List<ProductOutputModel>? ProductData { get; set; } 
    }

    public record ProductOutputModel
    {
        public Guid? Id { get; set; }
        public bool IsComposite { get; set; } = false;

        public Guid? SupplierId { get; set; }

        public int ProductClassId { get; set; }

        public int ProductStatusId { get; set; }

        public int ProductTypeId { get; set; }

        public int ProductCategoryId { get; set; }

        public Guid? ManufacturerId { get; set; }

        public string Code { get; set; } = null!;

        public string Description { get; set; } = null!;

        public double UnitPrice { get; set; }

        public string CurrencyCode { get; set; } = null!;

        public bool EnforceUniqueness { get; set; }

        public bool IsDiscontinued { get; set; }

        public int? mig_prod_id { get; set; }

        public bool IsDeleted { get; set; }

        public bool IsActive { get; set; }

        public DateTimeOffset Created { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTimeOffset? Modified { get; set; }

        public Guid? ModifiedBy { get; set; }

        public ProductManufacturer? Manufacturer { get; set; }

        public ProductCategoryOutputModel? ProductCategory { get; set; }

        public ProductClassOutputModel? ProductClass { get; set; }

        public ProductStatusOutputModel? ProductStatus { get; set; }

        public ProductTypeOutputModel? ProductType { get; set; }

        public SupplierOutputModel? Supplier { get; set; }

        public ProductOutputModel ParentProduct { get; } = new ProductOutputModel();
        public IList<ProductOutputModel> ChildProducts { get; } = new List<ProductOutputModel>();
    }

    public record ProductExportOutputModel 
    {
        public Guid? Id { get; set; }

        public Guid? SupplierId { get; set; }

        public int ProductClassId { get; set; }

        public int ProductStatusId { get; set; }

        public int ProductTypeId { get; set; }

        public int ProductCategoryId { get; set; }

        public Guid? ManufacturerId { get; set; }

        public string Code { get; set; } = null!;

        public string Description { get; set; } = null!;

        public double UnitPrice { get; set; }

        public string CurrencyCode { get; set; } = null!;

        public bool EnforceUniqueness { get; set; }

        public bool IsDiscontinued { get; set; }

        public int? mig_prod_id { get; set; }

        public bool IsDeleted { get; set; }

        public bool IsActive { get; set; }

        public DateTimeOffset Created { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTimeOffset? Modified { get; set; }

        public Guid? ModifiedBy { get; set; }

        public ProductManufacturer? Manufacturer { get; set; }

        public ProductCategoryOutputModel? ProductCategory { get; set; }

        public ProductClassOutputModel? ProductClass { get; set; }

        public ProductStatusOutputModel? ProductStatus { get; set; }

        public ProductTypeOutputModel? ProductType { get; set; }

        public SupplierOutputModel? Supplier { get; set; }

    }

    public record ProductManufacturer : BaseOutputModel
    {
    }

    public record ProductStatusOutputModel : BaseOutputModel
    {
    }

    public record SupplierOutputModel : BaseOutputModel
    {
    }

}
