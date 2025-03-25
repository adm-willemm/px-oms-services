using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetVATTypesHandler : IRequestHandler<GetVATTypesQuery, OMSResponse>
{
    private readonly IUtilitiesService _UtilitiesService;

    public GetVATTypesHandler(IUtilitiesService retailerService)
    {
        _UtilitiesService = retailerService;
    }    

    public async Task<OMSResponse> Handle(GetVATTypesQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _UtilitiesService.GetVATTypes(), "VAT Types record/s found!");
    }
}
