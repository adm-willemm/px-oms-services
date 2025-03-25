using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;
using OMS.WMS.Company.Service.Query.Retailer;
using OMS.WMS.Utilities.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetTemplateNamesHandler : IRequestHandler<GetTemplateNamesQuery, OMSResponse>
{
    private readonly IUtilitiesService _UtilitiesService;

    public GetTemplateNamesHandler(IUtilitiesService retailerService)
    {
        _UtilitiesService = retailerService;
    }    

    public async Task<OMSResponse> Handle(GetTemplateNamesQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _UtilitiesService.GetTemplateNames(), "Template Names record/s found!");
    }
}
