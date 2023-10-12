using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Contract;

public interface IProductService
{
    Task<SpResponse> CreateProductAsync(Product product);
    Task<SpResponse> UpdateProductAsync(Product product);
    Task<IEnumerable<Product>> GetProductsByFilterAsync(ProductsFiltersInputModel filters);
    Task<Product?> GetProductAsync(Guid productId);
    Task<SpResponse> DeleteProductAsync(Product product);
    Task<Product?> GetProductByIdAsync(Guid productId);
    Task<SpResponse> UpdateProductStatusAsync(Product product);
    Task<IEnumerable<Product>> GetProductsForExportByFilterAsync(ProductCsvExportInputModel filters);

}