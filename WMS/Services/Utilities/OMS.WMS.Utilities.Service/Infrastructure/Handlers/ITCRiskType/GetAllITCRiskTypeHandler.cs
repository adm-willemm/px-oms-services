using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllITCRiskTypeHandler : IRequestHandler<GetAllITCRiskTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllITCRiskTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllITCRiskTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllITCRiskType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<ITCRiskTypeDto>>());
    }
}