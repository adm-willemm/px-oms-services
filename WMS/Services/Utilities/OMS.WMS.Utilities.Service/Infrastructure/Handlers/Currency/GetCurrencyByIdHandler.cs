using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetCurrencyByIdHandler : IRequestHandler<GetCurrencyByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetCurrencyByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetCurrencyByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetCurrencyById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<CurrencyDto>());
    }
}