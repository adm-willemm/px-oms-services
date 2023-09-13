using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Contract;

public interface IProductService
{
    Task<SpResponse> CreateProductAsync(Product product);     
    Task<SpResponse> UpdateProductAsync(Product product);   
    Task<IEnumerable<Product>> GetProductsByFilterAsync(GetProductsByFiltersInputModel filters);  
    Task<SpResponse> DeleteProductAsync(Product product);
    Task<Product?> GetProductByIdAsync(Guid productId);
}