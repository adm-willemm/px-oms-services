using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Contract;

public interface IProductService
{
    Task<SpResponse> CreateProductAsync(Product product);
    Task<SpResponse> UpdateProductAsync(Product product);
    Task<PageData<Product>> GetProductsByFilterAsync(ProductsFiltersInputModel filters);
    Task<Product?> GetProductAsync(Guid productId);
    Task<SpResponse> DeleteProductAsync(Product product);
    Task<Product?> GetProductByIdAsync(Guid productId);
    Task<SpResponse> UpdateProductStatusAsync(Product product);
    Task<PageData<Product>> GetProductsForExportByFilterAsync(ProductCsvExportInputModel filters);
    Task<Product?> GetOneProductAsync(Guid productId); 
}