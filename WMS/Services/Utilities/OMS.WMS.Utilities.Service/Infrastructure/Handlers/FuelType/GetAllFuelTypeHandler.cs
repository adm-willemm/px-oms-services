using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllFuelTypeHandler : IRequestHandler<GetAllFuelTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllFuelTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllFuelTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllFuelType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<FuelTypeDto>>());
    }
}