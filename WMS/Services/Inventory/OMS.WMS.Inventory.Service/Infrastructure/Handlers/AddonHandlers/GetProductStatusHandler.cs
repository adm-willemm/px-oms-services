using OMS.WMS.Inventory.Service.Infrastructure.Queries.Addons;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class GetProductStatusHandler : IRequestHandler<GetProductStatusQuery, OMSResponse>
{
    private readonly IAddonsService _addOns;

    public GetProductStatusHandler(IAddonsService addOns)
    {
        _addOns = addOns;
    }

    public async Task<OMSResponse> Handle(GetProductStatusQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _addOns.GetAllProductStatusAsync()).Adapt<IEnumerable<InventoryStatusOutputModel>>());
    }
}