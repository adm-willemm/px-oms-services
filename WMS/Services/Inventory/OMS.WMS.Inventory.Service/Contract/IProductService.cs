using BuildingBlocks.Domain.Models;
using OMS.WMS.Inventory.Service.Models;
using OMS.WMS.Inventory.Service.Models.Filters;
using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Contract;

public interface IProductService
{
    Task<SpResponse> CreateProductAsync(Product product);
    Task<SpResponse> UpdateProductAsync(Product product);
    Task<PageData<Product>> GetProductsByFilterAsync(ProductsFiltersInputModel filters);
    Task<PageData<Product>> GetProductsByFilterAsync(PaginationModel pagination, GetProductsFilter filters, CancellationToken token = default);
    Task<Product?> GetProductAsync(Guid productId);
    Task<SpResponse> DeleteProductAsync(Product product);
    Task<Product?> GetProductByIdAsync(Guid productId);
    Task<SpResponse> UpdateProductStatusAsync(Product product);
    Task<PageData<Product>> GetProductsForExportByFilterAsync(ProductCsvExportInputModel filters);
    Task<Product?> GetOneProductAsync(Guid productId);
    Task<PageData<Product>> GetChildProducts(PaginationModel pagination, Guid parentProductId);

    Task<SpResponse> CreateParentCompositeProductAsync(Guid ParentProductId, Guid ChildProductId);

    Task<SpResponse> CreateChildCompositeProductAsync(Guid ChildProductId, Guid ParentProductId);

    Task<IEnumerable<Product>> GetChildProductsByParentId(Guid ParentProductId);
    Task<IEnumerable<Product>> GetParentProductsByChildId(Guid ChildProductId);
    Task<Order> PlaceProductOrder(OrderRequest order);

    Task<List<Order>> GetOrders();

    Task<List<Product>> GetProductList();
}