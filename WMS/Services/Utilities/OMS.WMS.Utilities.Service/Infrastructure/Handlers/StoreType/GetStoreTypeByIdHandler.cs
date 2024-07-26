using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetStoreTypeByIdHandler : IRequestHandler<GetStoreTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetStoreTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetStoreTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetStoreTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<StoreTypeDto>());
    }
}