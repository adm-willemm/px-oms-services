using Azure.Core;
using Azure;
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
        var data = await _productService.GetProductsByFilterAsync(query.pagination, query.Filter, cancellationToken);
        var mappedData = data.EntityData.Adapt(productPaginatedData.ProductData);

        ProductOutputPaginatedData pagedData = new()
        {
            TotalProducts = data.TotalCount,
            ProductData = mappedData
        };

        pagedData.TotalPages = (int)Math.Ceiling(data.TotalCount / (double)query.pagination.PageSize);
        pagedData.TotalProducts = data.TotalCount;
        pagedData.CurrentPage = query.pagination.Page; 
        pagedData.PageSize = query.pagination.PageSize;

        //pagedData.ProductData!.SortByProperty(c => c.Created, sortBy: query.pagination.SortBy);
        return OMSResponse.CustomExistsResponse(pagedData);
    }
}

