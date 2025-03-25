using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllDistrictHandler : IRequestHandler<GetAllDistrictQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllDistrictHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllDistrictQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllDistrict();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<DistrictDto>>());
    }
}