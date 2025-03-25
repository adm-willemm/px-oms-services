using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;
using OMS.WMS.Company.Service.Query.Retailer;
using OMS.WMS.Utilities.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetBusinessDaysHandler : IRequestHandler<GetBusinessDaysQuery, OMSResponse>
{
    private readonly IUtilitiesService _UtilitiesService;

    public GetBusinessDaysHandler(IUtilitiesService retailerService)
    {
        _UtilitiesService = retailerService;
    }    

    public async Task<OMSResponse> Handle(GetBusinessDaysQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _UtilitiesService.GetBusinessDays(), "Business Days record/s found!");
    }
}
