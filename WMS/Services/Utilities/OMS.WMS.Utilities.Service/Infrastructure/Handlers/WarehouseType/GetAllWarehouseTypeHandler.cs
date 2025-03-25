using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllWarehouseTypeHandler : IRequestHandler<GetAllWarehouseTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllWarehouseTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllWarehouseTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllWarehouseType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<WarehouseTypeDto>>());
    }
}