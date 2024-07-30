using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllWHTClassHandler : IRequestHandler<GetAllWHTClassQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllWHTClassHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllWHTClassQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllWHTClass();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<WHTClassDto>>());
    }
}