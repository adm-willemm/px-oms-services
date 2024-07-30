using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllRetailerTypeHandler : IRequestHandler<GetAllRetailerTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllRetailerTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllRetailerTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllRetailerType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<RetailerTypeDto>>());
    }
}