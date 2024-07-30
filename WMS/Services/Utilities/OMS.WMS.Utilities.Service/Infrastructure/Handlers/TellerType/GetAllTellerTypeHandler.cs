using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllTellerTypeHandler : IRequestHandler<GetAllTellerTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllTellerTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllTellerTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllTellerType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<TellerTypeDto>>());
    }
}