using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.RetailerUtilities;

namespace OMS.WMS.Company.Service.Handler.RetailerUtilities;

public class GetTerminalTypesHandler : IRequestHandler<GetTerminalTypesQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _retailerUtilityService;
    public GetTerminalTypesHandler(IRetailerUtilityService retailerUtilityService)
    {
        _retailerUtilityService = retailerUtilityService;  
    }

    public async Task<OMSResponse> Handle(GetTerminalTypesQuery request, CancellationToken cancellationToken)
    {
        var response = await _retailerUtilityService.GetTerminalTypes();
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<List<TerminalTypeDto>>());
    }
}