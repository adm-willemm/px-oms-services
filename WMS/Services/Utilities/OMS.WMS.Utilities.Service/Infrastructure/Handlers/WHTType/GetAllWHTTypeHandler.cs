using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllWHTTypeHandler : IRequestHandler<GetAllWHTTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllWHTTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllWHTTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllWHTType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<WHTTypeDto>>());
    }
}