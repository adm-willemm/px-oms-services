using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetOnlineTypeByIdHandler : IRequestHandler<GetOnlineTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetOnlineTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetOnlineTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetOnlineTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<OnlineTypeDto>());
    }
}