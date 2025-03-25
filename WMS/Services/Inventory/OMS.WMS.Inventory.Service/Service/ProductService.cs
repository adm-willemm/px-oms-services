using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Enums;
using BuildingBlocks.Domain.Models;
using Mapster.Utils;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using OMS.WMS.Inventory.Service.Models;
using OMS.WMS.Inventory.Service.Models.Filters;
using OMS.WMS.Inventory.Service.Models.Input;
using System.Linq.Expressions;

namespace OMS.WMS.Inventory.Service.Service;

public class ProductService : IProductService
{
    private readonly IRepositoryService<Product> _productRepository;
    private readonly OMSWMSDbContext _context;
    public ProductService(
        IRepositoryService<Product> productRepository,
        OMSWMSDbContext context
        )
    {
        _productRepository = productRepository;
        _context = context;
    }

    public async Task<SpResponse> CreateProductAsync(Product product)
    {
        product.Id = Guid.NewGuid();
        product.Created = DateTimeOffset.Now;
        product.Modified = DateTimeOffset.Now;
        var result = await _productRepository.CreateAsync(product);
        return result.GetSpCreateResponse<Product>(product);
    }

    public async Task<SpResponse> DeleteProductAsync(Product product)
    {
        product.Modified = DateTimeOffset.Now;
        var result = await _productRepository.UpdateAsync(product);
        return result.GetSpDeleteResponse<Product>();
    }

    public async Task<Product?> GetOneProductAsync(Guid productId)
    {
        var data = await _productRepository.GetOneAsync(x => x.IsActive && !x.IsDeleted && x.Id == productId);
        return data;
    }

    public async Task<Product?> GetProductByIdAsync(Guid productId)
    {
        var data = await _productRepository.GetSingleAsync(x => x.IsActive && !x.IsDeleted && x.Id == productId, true);
        return data;
    }

    public async Task<Product?> GetProductAsync(Guid productId)
        => await _productRepository.GetByKeyAsync(
                                    filter: filter => filter.IsActive && filter.Id == productId,
                                    includeFunc: query => query.Include(e => e.ProductCategory)
                                                            .Include(e => e.ProductClass)
                                                            .Include(e => e.ProductStatus)
                                                            .Include(e => e.ProductType)
                                                            .Include(e => e.Supplier));



    public async Task<PageData<Product>> GetProductsByFilterAsync(PaginationModel pagination, GetProductsFilter filters, CancellationToken token = default)
    {
        Expression<Func<Product, bool>> filter = p => (!p.IsDeleted && p.IsActive);

        if (filters.ProductStatusId != null && filters.ProductStatusId.HasValue)
        {
            filter = filter.And(p => p.ProductStatusId == filters.ProductStatusId.Value);
        }

        if (filters.ProductClassId != null && filters.ProductClassId.HasValue)
        {
            filter = filter.And(p => p.ProductClassId == filters.ProductClassId.Value);
        }

        if (filters.ProductTypeId != null && filters.ProductTypeId.HasValue)
        {
            filter = filter.And(p => p.ProductTypeId == filters.ProductTypeId.Value);
        }

        if (filters.ProductCategoryId != null && filters.ProductCategoryId.HasValue)
        {
            filter = filter.And(p => p.ProductCategoryId == filters.ProductCategoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filters.ProductCode))
        {
            filter = filter.And(p => p.Code.Contains(filters.ProductCode));
        }

        if (!string.IsNullOrWhiteSpace(filters.ProductName))
        {
            filter = filter.And(p => p.Description.Contains(filters.ProductName));
        }

        if (!string.IsNullOrWhiteSpace(filters.SupplierName))
        {
            filter = filter.And(p => p.Supplier.Description.Contains(filters.SupplierName));
        }

        if (filters.IsComposite.HasValue)
        {
            filter = filter.And(e => e.IsComposite == filters.IsComposite);
        }
        // Include related entities in the query
        return await _productRepository.GetPagedAsync(
                            pagination: new BuildingBlocks.Domain.Models.PaginationModel { Page = pagination.Page, PageSize = pagination.PageSize },
                            filter: filter,
                            includeFunc: query => query.Include(e => e.ProductCategory)
                                                    .Include(e => e.ProductClass)
                                                    .Include(e => e.ProductStatus)
                                                    .Include(e => e.ProductType)
                                                    .Include(e => e.Supplier),
                            pagination.SortBy);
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
        return await _productRepository.GetPagedAsync(
                            pagination: new BuildingBlocks.Domain.Models.PaginationModel { Page = filters.PageNumber, PageSize = filters.PageSize },
                            filter: filter,
                            includeFunc: query => query.Include(e => e.ProductCategory)
                                                    .Include(e => e.ProductClass)
                                                    .Include(e => e.ProductStatus)
                                                    .Include(e => e.ProductType)
                                                    .Include(e => e.Supplier),
                            orderBy: "Created");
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
        return await _productRepository.GetPagedAsync(
                                pagination: new BuildingBlocks.Domain.Models.PaginationModel { Page = filters.PageNumber, PageSize = filters.PageSize },
                                filter: filter,
                                includeFunc: query => query.Include(e => e.ProductCategory)
                                                        .Include(e => e.ProductClass)
                                                        .Include(e => e.ProductStatus)
                                                        .Include(e => e.ProductType)
                                                        .Include(e => e.Supplier),
                                orderBy: "Created");
    }

    public async Task<SpResponse> UpdateProductAsync(Product product)
    {
        product.Modified = DateTimeOffset.Now;
        var result = await _productRepository.UpdateEntityAsync(product);
        return result.GetSpUpdateResponse<Product>(product);
    }

    public async Task<SpResponse> UpdateProductStatusAsync(Product product)
    {
        product.Modified = DateTimeOffset.Now;
        var result = await _productRepository.UpdateEntityAsync(product);
        return result.GetSpStatusSetResponse<Product>(product.ProductStatusId.ToEnumString<ProductStatusEnum>());
    }

    public async Task<PageData<Product>> GetChildProducts(PaginationModel pagination, Guid parentProductId)
    {
        Expression<Func<Product, bool>> filter = p => (p.ParentProductId == parentProductId);
        return await _productRepository.GetPagedAsync(
                            pagination: new BuildingBlocks.Domain.Models.PaginationModel { Page = pagination.Page, PageSize = pagination.PageSize },
                            filter: filter,
                            includeFunc: query => query.Include(e => e.ProductCategory)
                                                    .Include(e => e.ProductClass)
                                                    .Include(e => e.ProductStatus)
                                                    .Include(e => e.ProductType)
                                                    .Include(e => e.Supplier),
                            pagination.SortBy);
    }

    public async Task<SpResponse> CreateParentCompositeProductAsync(Guid ParentProductId, Guid ChildProductId)
    {
        var parentProduct = await _productRepository.GetOneAsync(c => c.Id == ParentProductId);
        var childProduct = await _productRepository.GetOneAsync(c => c.Id == ChildProductId);

        if (parentProduct.IsComposite)
            parentProduct.ChildProducts.Add(childProduct);

        var result = await _productRepository.UpdateEntityAsync(parentProduct);
        return result.GetSpUpdateResponse<Product>();
    }

    public async Task<SpResponse> CreateChildCompositeProductAsync(Guid ChildProductId, Guid ParentProductId)
    {
        var childProduct = await _productRepository.GetOneAsync(c => c.Id == ChildProductId);
        var parentProduct = await _productRepository.GetOneAsync(c => c.Id == ParentProductId);

        if (parentProduct.IsComposite)
            childProduct.ParentProducts.Add(parentProduct);

        var result = await _productRepository.UpdateEntityAsync(childProduct);
        return result.GetSpUpdateResponse<Product>();
    }

    public async Task<IEnumerable<Product>> GetChildProductsByParentId(Guid ParentProductId)
    {
        var parentProduct = await _productRepository.GetByKeyAsync(
                                    filter: filter => filter.Id == ParentProductId,
                                    includeFunc: query => query.Include(e => e.ChildProducts)
                                                            .Include(e => e.ParentProducts));
        return parentProduct.ChildProducts;
    }

    public async Task<IEnumerable<Product>> GetParentProductsByChildId(Guid ChildProductId)
    {
        var parentProduct = await _productRepository.GetByKeyAsync(
                                    filter: filter => filter.Id == ChildProductId,
                                    includeFunc: query => query.Include(e => e.ChildProducts)
                                                            .Include(e => e.ParentProducts));
        return parentProduct.ParentProducts;
    }

    public Task<Order> PlaceProductOrder(Order order)
    {
        throw new NotImplementedException();
    }

    public async Task<Order> PlaceProductOrder(OrderRequest order)
    {
        Order newOrder = new Order()
        {
            Comments = order.Comments,
            Created = DateTime.Now,
            CreatedBy = Guid.Empty,
            OrderStatusId = 1,
            RetailerId = order.RetailerID,
            TellerId = order.TellerID.ToString(),
            TerminalId = order.TerminalID.ToString()
        };

        newOrder.OrderItems = new List<OrderItem>();

        foreach (var item in order.Items)
        {
            Guid productId = GetProductByExternalCode(item.ExternalCode);

            OrderItem orderItem = new OrderItem()
            {
                Quantity = item.Quantity,
                Created = DateTime.Now,
                CreatedBy = Guid.Empty,
                ProductId = productId
            };
            newOrder.OrderItems.Add(orderItem);
        }
        _context.Orders.Add(newOrder);
        await _context.SaveChangesAsync();
        newOrder = await GetOrder(newOrder.Id);
        return newOrder;
    }

    public async Task<Order> GetOrder(Guid orderId)
    {
        var query = from a in _context.Orders.Include("OrderStatus")
                    join c in _context.OrderStatuses on a.OrderStatusId equals c.Id
                    where a.Id == orderId
                    select a;

        return await query.FirstOrDefaultAsync();
    }

    public Guid GetProductByExternalCode(string externalCode)
    {
        return _context.Products.Where(a => a.ExternalCode == externalCode).FirstOrDefault().Id;
    }

    public async Task<List<Order>> GetOrders()
    {
        return await _context.Orders.Include(a => a.OrderItems).Include(b => b.OrderStatus).ToListAsync();
    }

    public async Task<List<Product>> GetProductList()
    {
        var result = await _context.Products.Where(a => a.IsActive == true && a.ExternalCode != "" && a.ExternalCode != null).ToListAsync();
        return result;
    }
}