
using BuildingBlocks.Domain.Models;
using Mapster;

namespace OMS.WMS.Company.Service.Handler.RetailerUtilities;

public class GetRetailerTellerTypesHandler : IRequestHandler<Query.Retailer.GetRetailerTellerTypesQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _retailerUtilityService;
    public GetRetailerTellerTypesHandler(IRetailerUtilityService retailerUtilityService)
    {
        _retailerUtilityService = retailerUtilityService;
    }

    public async Task<OMSResponse> Handle(Query.Retailer.GetRetailerTellerTypesQuery request, CancellationToken cancellationToken)
    {
        var response = await _retailerUtilityService.GetTellerTypes();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<TellerTypeDto>>());
    }
}
