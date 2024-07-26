using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetProvinceByIdHandler : IRequestHandler<GetProvinceByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetProvinceByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetProvinceByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetProvinceById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<ProvinceDto>());
    }
}