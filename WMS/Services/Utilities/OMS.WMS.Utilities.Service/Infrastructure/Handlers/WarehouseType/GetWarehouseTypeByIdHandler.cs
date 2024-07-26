using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetWarehouseTypeByIdHandler : IRequestHandler<GetWarehouseTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetWarehouseTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetWarehouseTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetWarehouseTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<WarehouseTypeDto>());
    }
}