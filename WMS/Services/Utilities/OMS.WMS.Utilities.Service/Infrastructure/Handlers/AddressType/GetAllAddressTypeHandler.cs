using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllAddressTypeHandler : IRequestHandler<GetAllAddressTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllAddressTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllAddressTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllAddressType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<AddressTypeDto>>());
    }
}