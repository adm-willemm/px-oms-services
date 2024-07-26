using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetB2BChannelByIdHandler : IRequestHandler<GetB2BChannelByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetB2BChannelByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetB2BChannelByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetB2BChannelById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<B2BChannelDto>());
    }
}