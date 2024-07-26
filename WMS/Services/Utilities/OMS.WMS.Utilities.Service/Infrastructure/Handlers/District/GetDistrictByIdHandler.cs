using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetDistrictByIdHandler : IRequestHandler<GetDistrictByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetDistrictByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetDistrictByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetMagisterialDistrictById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<DistrictDto>());
    }
}