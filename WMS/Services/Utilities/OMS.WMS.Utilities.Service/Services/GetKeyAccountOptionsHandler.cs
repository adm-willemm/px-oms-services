using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;
using OMS.WMS.Company.Service.Query.Retailer;
using OMS.WMS.Utilities.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetKeyAccountOptionsHandler : IRequestHandler<GetKeyAccountOptionsQuery, OMSResponse>
{
    private readonly IUtilitiesService _UtilitiesService;

    public GetKeyAccountOptionsHandler(IUtilitiesService retailerService)
    {
        _UtilitiesService = retailerService;
    }    

    public async Task<OMSResponse> Handle(GetKeyAccountOptionsQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _UtilitiesService.GetKeyAccountOptions(), "Key Account options record/s found!");
    }
}
