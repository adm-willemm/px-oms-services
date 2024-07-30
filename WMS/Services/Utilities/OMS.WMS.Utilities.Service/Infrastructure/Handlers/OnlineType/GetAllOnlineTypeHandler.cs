using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllOnlineTypeHandler : IRequestHandler<GetAllOnlineTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllOnlineTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllOnlineTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllOnlineType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<OnlineTypeDto>>());
    }
}