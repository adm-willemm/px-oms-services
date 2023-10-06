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
        var mappedData = data.Adapt(productPaginatedData.InventoryData);
        return OMSResponse.CustomExistsResponse(mappedData);
    }
}

