using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.RetailerUtilities;

namespace OMS.WMS.Company.Service.Handler.RetailerUtilities;

public class GetRetailerTypesHandler : IRequestHandler<GetRetailerTypesQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _retailerUtilityService;
    public GetRetailerTypesHandler(IRetailerUtilityService retailerUtilityService)
    {
        _retailerUtilityService = retailerUtilityService;
    }

    public async Task<OMSResponse> Handle(GetRetailerTypesQuery request, CancellationToken cancellationToken)
    {
        var response = await _retailerUtilityService.GetRetailerTypes();
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<List<RetailerTypeDto>>());
    }
}