using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAddressTypeByIdHandler : IRequestHandler<GetAddressTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAddressTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAddressTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAddressTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<AddressTypeDto>());
    }
}