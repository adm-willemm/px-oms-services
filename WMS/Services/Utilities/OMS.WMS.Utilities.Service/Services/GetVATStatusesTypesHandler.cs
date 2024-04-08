using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetVATStatusesTypesHandler : IRequestHandler<GetVATStatusesTypesQuery, OMSResponse>
{
    private readonly IUtilitiesService _UtilitiesService;

    public GetVATStatusesTypesHandler(IUtilitiesService retailerService)
    {
        _UtilitiesService = retailerService;
    }    

    public async Task<OMSResponse> Handle(GetVATStatusesTypesQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _UtilitiesService.GetVATStatusesTypes(), "VAT Status Types record/s found!");
    }
}
