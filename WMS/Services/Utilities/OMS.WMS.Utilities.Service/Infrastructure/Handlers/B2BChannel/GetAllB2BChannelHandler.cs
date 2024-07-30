using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllB2BChannelHandler : IRequestHandler<GetAllB2BChannelQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllB2BChannelHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllB2BChannelQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllB2BChannel();
        return OMSResponse.CustomExistsResponse(response);
    }
}