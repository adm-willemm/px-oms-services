using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.RetailerUtilities;

namespace OMS.WMS.Company.Service.Handler.RetailerUtilities;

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
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<List<StoreTypeDto>>());
    }
}