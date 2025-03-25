using OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class GetChildProductsByParentIdHandler : IRequestHandler<GetChildProductsByParentIdQuery, OMSResponse>
{
    private readonly IProductService _productService;

    public GetChildProductsByParentIdHandler(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<OMSResponse> Handle(GetChildProductsByParentIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _productService.GetChildProductsByParentId(query.parentProductId);
        //var mappedData = data?.Adapt<ProductOutputModel>();
        return OMSResponse.CustomExistsResponse(data);
    }
}

