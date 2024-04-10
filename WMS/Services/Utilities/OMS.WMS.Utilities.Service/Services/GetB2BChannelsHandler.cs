using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;
using OMS.WMS.Company.Service.Query.Retailer;
using OMS.WMS.Utilities.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetB2BChannelsHandler : IRequestHandler<GetB2BChannelsQuery, OMSResponse>
{
    private readonly IUtilitiesService _UtilitiesService;

    public GetB2BChannelsHandler(IUtilitiesService retailerService)
    {
        _UtilitiesService = retailerService;
    }    

    public async Task<OMSResponse> Handle(GetB2BChannelsQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _UtilitiesService.GetB2BChannels(), "B2B Channels record/s found!");
    }
}
