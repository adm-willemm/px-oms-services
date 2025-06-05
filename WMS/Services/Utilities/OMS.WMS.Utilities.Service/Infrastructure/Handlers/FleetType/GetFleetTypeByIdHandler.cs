using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetFleetTypeByIdHandler : IRequestHandler<GetFleetTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetFleetTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetFleetTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetFleetTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<FleetTypeDto>());
    }
}