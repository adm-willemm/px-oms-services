using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetFuelTypeByIdHandler : IRequestHandler<GetFuelTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetFuelTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetFuelTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetFuelTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<FuelTypeDto>());
    }
}