using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllProvinceHandler : IRequestHandler<GetAllProvinceQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllProvinceHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllProvinceQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllProvince();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<ProvinceDto>>());
    }
}