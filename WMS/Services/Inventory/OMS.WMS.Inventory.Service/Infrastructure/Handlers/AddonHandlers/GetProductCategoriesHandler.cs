using OMS.WMS.Inventory.Service.Infrastructure.Queries.Addons;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.AddonHandlers;

public class GetProductCategoriesHandler : IRequestHandler<GetProductCategoriesQuery, OMSResponse>
{
    private readonly IAddonsService _addOns;

    public GetProductCategoriesHandler(IAddonsService addOns)
    {
        _addOns = addOns;
    }

    public async Task<OMSResponse> Handle(GetProductCategoriesQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _addOns.GetAllProductCategoriesAsync()).Adapt<IEnumerable<ProductCategoryOutputModel>>());
    }
}