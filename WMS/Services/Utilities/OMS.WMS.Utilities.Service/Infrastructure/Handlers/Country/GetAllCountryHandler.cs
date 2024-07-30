using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllCountryHandler : IRequestHandler<GetAllCountryQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllCountryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllCountryQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllCountry();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<AddressTypeDto>>());
    }
}