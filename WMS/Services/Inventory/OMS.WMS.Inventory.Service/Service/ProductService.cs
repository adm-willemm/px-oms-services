using BuildingBlocks.Domain.Enums;
using OMS.WMS.Inventory.Service.Models.Input;
using System.Linq.Expressions;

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

    public async Task<Product?> GetProductAsync(Guid productId)
    {
        Expression<Func<Product, bool>> filter = p => (!p.IsDeleted && p.IsActive && p.Id == productId);

        // Include related entities in the query
        var product = await _productRepository.GetByIdAsync(
            filter,
            includeProperties: "ProductCategory,ProductClass,ProductStatus,ProductType,Supplier"
        );
        return product;
    }

    public async Task<PageData<Product>> GetProductsByFilterAsync(ProductsFiltersInputModel filters)
    {
        Expression<Func<Product, bool>> filter = p => (!p.IsDeleted && p.IsActive);

        if (!string.IsNullOrWhiteSpace(filters.ProductStatusIds))
        {
            var productStatusIdsArray = filters.ProductStatusIds.Split(',').Select(int.Parse);
            filter = filter.And(p => productStatusIdsArray.Contains(p.ProductStatusId)); 
        }
                
        if (!string.IsNullOrWhiteSpace(filters.ProductClassIds))
        {
            var productStatusIdsArray = filters.ProductClassIds.Split(',').Select(int.Parse);
            filter = filter.And(p => productStatusIdsArray.Contains(p.ProductClassId)); 
        }
        
        if (!string.IsNullOrWhiteSpace(filters.ProductTypeIds))
        {
            var productTypeIdsArray = filters.ProductTypeIds.Split(',').Select(int.Parse);
            filter = filter.And(p => productTypeIdsArray.Contains(p.ProductTypeId));
        }

        if (!string.IsNullOrWhiteSpace(filters.CategoryIds))
        {
            var categoryIdsArray = filters.CategoryIds.Split(',').Select(int.Parse);
            filter = filter.And(p => categoryIdsArray.Contains(p.ProductCategoryId));
        }

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            filter = filter.And(p => p.Description.Contains(filters.Search));
        }

        // Include related entities in the query
        var crmCases = await _productRepository.GetFilteredAndPagedAsync(
            filter,
            filters.PageNumber,
            filters.PageSize,
            includeProperties: "ProductCategory,ProductClass,ProductStatus,ProductType,Supplier",
            "Created"
        );

        return crmCases;
    } 
    
    public async Task<PageData<Product>> GetProductsForExportByFilterAsync(ProductCsvExportInputModel filters)
    {
        Expression<Func<Product, bool>> filter = p => (!p.IsDeleted && p.IsActive);

        if (filters.ProductStatusIds.IsNotNullOrEmpty())
        {
            var productStatusIdsArray = filters.ProductStatusIds.Split(',').Select(int.Parse);
            filter = filter.And(p => productStatusIdsArray.Contains(p.ProductStatusId)); 
        }
        
        if (filters.ProductTypeIds.IsNotNullOrEmpty())
        {
            var productTypeIdsArray = filters.ProductTypeIds.Split(',').Select(int.Parse);
            filter = filter.And(p => productTypeIdsArray.Contains(p.ProductTypeId));
        }

        if (filters.CategoryIds.IsNotNullOrEmpty())
        {
            var categoryIdsArray = filters.CategoryIds.Split(',').Select(int.Parse);
            filter = filter.And(p => categoryIdsArray.Contains(p.ProductCategoryId));
        }

        if (filters.IsActive.IsNotNull())
        {
            filter = filter.And(p => p.IsActive == filters.IsActive);
        }

        // Include related entities in the query
        var crmCases = await _productRepository.GetFilteredAndPagedAsync(
            filter,
            filters.PageNumber,
            filters.PageSize,
            includeProperties: "ProductCategory,ProductClass,ProductStatus,ProductType,Supplier",
            "Created"
        );

        return crmCases;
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