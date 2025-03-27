using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllActiveFuelTypeHandler : IRequestHandler<GetAllActiveFuelTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllActiveFuelTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllActiveFuelTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllActiveFuelType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<FuelTypeDto>>());
    }
}