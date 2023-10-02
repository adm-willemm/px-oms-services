using OMS.WMS.Inventory.Service.Infrastructure.Queries.Addons;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class GetProductClassesHandler : IRequestHandler<GetProductClassesQuery, OMSResponse>
{
    private readonly IAddonsService _addOns;

    public GetProductClassesHandler(IAddonsService addOns)
    {
        _addOns = addOns;
    }

    public async Task<OMSResponse> Handle(GetProductClassesQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _addOns.GetAllProductClassesAsync()).Adapt<IEnumerable<ProductClassOutputModel>>());
    }
}