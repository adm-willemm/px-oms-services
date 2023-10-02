using OMS.WMS.Inventory.Service.Infrastructure.Queries.Addons;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class GetProductTypesHandler : IRequestHandler<GetProductTypesQuery, OMSResponse>
{
    private readonly IAddonsService _addOns;

    public GetProductTypesHandler(IAddonsService addOns)
    {
        _addOns = addOns;
    }

    public async Task<OMSResponse> Handle(GetProductTypesQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _addOns.GetAllProductTypesAsync()).Adapt<IEnumerable<ProductTypeOutputModel>>());
    }
}