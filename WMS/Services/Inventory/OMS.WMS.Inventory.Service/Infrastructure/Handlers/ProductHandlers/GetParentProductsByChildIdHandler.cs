using OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class GetParentProductsByChildIdHandler : IRequestHandler<GetParentProductsByChildIdQuery, OMSResponse>
{
    private readonly IProductService _productService;

    public GetParentProductsByChildIdHandler(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<OMSResponse> Handle(GetParentProductsByChildIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _productService.GetParentProductsByChildId(query.childProductId);
        //var mappedData = data?.Adapt<ProductOutputModel>();
        return OMSResponse.CustomExistsResponse(data);
    }
}

