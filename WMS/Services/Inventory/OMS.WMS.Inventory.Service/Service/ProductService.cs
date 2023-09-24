using BuildingBlocks.Domain.Enums;
using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Service;

public class ProductService : IProductService
{
    private readonly IRepositoryService<Product> _productRepository;
    public ProductService(
        IRepositoryService<Product> productRepository
        )
    {
        _productRepository = productRepository;
    }

    public async Task<SpResponse> CreateProductAsync(Product product)
    {
        var result = await _productRepository.CreateAsync(product);
        return result.GetSpCreateResponse<Product>();
    }

    public async Task<SpResponse> DeleteProductAsync(Product product)
    { 
        var result = await _productRepository.UpdateAsync(product);
        return result.GetSpDeleteResponse<Product>();
    }

    public async Task<Product?> GetProductByIdAsync(Guid productId) 
    {
        var data = await _productRepository.GetSingleAsync(x => x.IsActive && !x.IsDeleted && x.Id == productId, true); 
        return data;
    }

    public Task<IEnumerable<Product>> GetProductsByFilterAsync(ProductsFiltersInputModel filters)
    {
        throw new NotImplementedException();
    }

    public async Task<SpResponse> UpdateProductAsync(Product product)
    {
        var result = await _productRepository.UpdateEntityAsync(product);
        return result.GetSpUpdateResponse<Product>();
    }

    public async Task<SpResponse> UpdateProductStatusAsync(Product product) 
    {
        var result = await _productRepository.UpdateEntityAsync(product);
        return result.GetSpStatusSetResponse<Product>(product.ProductStatusId.ToEnumString<ProductStatusEnum>());
    }
}