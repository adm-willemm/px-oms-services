using OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class GetProductByIdCommandHandler : IRequestHandler<GetProductByIdQuery, OMSResponse>
{
    private readonly IProductService _productService;

    public GetProductByIdCommandHandler(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<OMSResponse> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _productService.GetProductByIdAsync(query.ProductId);
        var mappedData = data?.Adapt<ProductOutputModel>();
        return OMSResponse.CustomExistsResponse(mappedData);
    }
}

