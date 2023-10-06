using OMS.WMS.Inventory.Service.Infrastructure.Queries.Addons;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.AddonHandlers;

public class GetUOMCategoriesHandler : IRequestHandler<GetUOMCategoriesQuery, OMSResponse> 
{
    private readonly IAddonsService _addOns;

    public GetUOMCategoriesHandler(IAddonsService addOns) 
    {
        _addOns = addOns;
    } 

    public async Task<OMSResponse> Handle(GetUOMCategoriesQuery query, CancellationToken cancellationToken) 
    {
        return OMSResponse.CustomExistsResponse((await _addOns.GetAllUOMCategoriesAsync()).Adapt<IEnumerable<UOMCategoryOutputModel>>());
    }
}