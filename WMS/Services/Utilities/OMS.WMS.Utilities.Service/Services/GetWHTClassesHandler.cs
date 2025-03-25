using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;
using OMS.WMS.Company.Service.Query.Retailer;
using OMS.WMS.Utilities.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetWHTClassesHandler : IRequestHandler<GetWHTClassesQuery, OMSResponse>
{
    private readonly IUtilitiesService _UtilitiesService;

    public GetWHTClassesHandler(IUtilitiesService retailerService)
    {
        _UtilitiesService = retailerService;
    }    

    public async Task<OMSResponse> Handle(GetWHTClassesQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _UtilitiesService.GetWHTClasses(), "WHT Classes record/s found!");
    }
}
