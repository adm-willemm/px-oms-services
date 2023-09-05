using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Retailer.Service.Query.RetailerUtilities;

namespace OMS.WMS.Retailer.Service.Handler.RetailerUtilities;

public class GetStoreTypesHandler : IRequestHandler<GetStoreTypesQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _retailerUtilityService;
    public GetStoreTypesHandler(IRetailerUtilityService retailerUtilityService)
    {
        _retailerUtilityService = retailerUtilityService;
    }

    public async Task<OMSResponse> Handle(GetStoreTypesQuery request, CancellationToken cancellationToken)
    {
        var response = await _retailerUtilityService.GetStoreTypes();
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<StoreTypeDto>>());
    }
}