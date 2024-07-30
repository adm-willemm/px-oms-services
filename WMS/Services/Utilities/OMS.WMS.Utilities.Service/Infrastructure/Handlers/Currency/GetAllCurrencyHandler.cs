using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllCurrencyHandler : IRequestHandler<GetAllCurrencyQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllCurrencyHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllCurrencyQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllCurrency();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<CurrencyDto>>());
    }
}