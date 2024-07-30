using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllProductClassHandler : IRequestHandler<GetAllProductClassQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllProductClassHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllProductClassQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllProductClass();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<ProductClassDto>>());
    }
}