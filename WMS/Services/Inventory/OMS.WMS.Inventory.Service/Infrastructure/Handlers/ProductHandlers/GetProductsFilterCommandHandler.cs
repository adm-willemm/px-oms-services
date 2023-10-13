using OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class GetProductsFilterCommandHandler : IRequestHandler<GetProductsByFiltersQuery, OMSResponse>
{
    private readonly IProductService _productService;

    public GetProductsFilterCommandHandler(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<OMSResponse> Handle(GetProductsByFiltersQuery query, CancellationToken cancellationToken)
    {
        var productPaginatedData = new ProductOutputPaginatedData();
        var data = await _productService.GetProductsByFilterAsync(query.ProductsFiltersInput);
        var mappedData = data.EntityData.Adapt(productPaginatedData.ProductData);

        ProductOutputPaginatedData pagedData = new()
        {
            TotalProducts = data.TotalCount,
            ProductData = mappedData
        };

        var details = PagedList<ProductOutputModel>.Create(mappedData!, query.ProductsFiltersInput.PageNumber, query.ProductsFiltersInput.PageSize, pagedData.TotalProducts);

        if (details.IsNull())
        {
            return OMSResponse.CustomExistsResponse(details);
        }

        pagedData.TotalPages = details.TotalPages;
        pagedData.TotalProducts = details.TotalCount;
        pagedData.CurrentPage = details.CurrentPage; 
        pagedData.PageSize = details.PageSize;

        pagedData.ProductData!.SortByProperty(c => c.Created, sortBy: query.ProductsFiltersInput.SortBy);
        return OMSResponse.CustomExistsResponse(pagedData);
    }
}

