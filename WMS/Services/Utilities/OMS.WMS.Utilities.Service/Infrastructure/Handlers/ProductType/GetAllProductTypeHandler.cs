using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllProductTypeHandler : IRequestHandler<GetAllProductTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllProductTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllProductTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllProductType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<ProductTypeDto>>());
    }
}