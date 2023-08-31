using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Retailer.Service.Query.RetailerUtilities;

namespace OMS.WMS.Retailer.Service.Handler.RetailerUtilities;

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
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<RetailerTypeDto>>());
    }
}