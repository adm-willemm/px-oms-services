using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetCurrenciesHandler : IRequestHandler<GetCurrenciesQuery, OMSResponse>
{
    private readonly IUtilitiesService _UtilitiesService;

    public GetCurrenciesHandler(IUtilitiesService retailerService)
    {
        _UtilitiesService = retailerService;
    }    

    public async Task<OMSResponse> Handle(GetCurrenciesQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _UtilitiesService.GetCurrencies(), "No Company Type record/s found!");
    }
}
