using OMS.WMS.Inventory.Service.Infrastructure.Queries.Addons;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class GetInventoryStatusHandler : IRequestHandler<GetInventoryStatusQuery, OMSResponse>
{
    private readonly IAddonsService _addOns;

    public GetInventoryStatusHandler(IAddonsService addOns)
    {
        _addOns = addOns;
    }

    public async Task<OMSResponse> Handle(GetInventoryStatusQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _addOns.GetAllInventoryStatusAsync()).Adapt<IEnumerable<InventoryStatusOutputModel>>());
    }
}