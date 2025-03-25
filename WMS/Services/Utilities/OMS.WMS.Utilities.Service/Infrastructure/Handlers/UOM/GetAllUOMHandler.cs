using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllUOMHandler : IRequestHandler<GetAllUOMQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllUOMHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllUOMQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllUOM();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<UOMDto>>());
    }
}