using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetCountryByIdHandler : IRequestHandler<GetCountryByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetCountryByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetCountryByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetCountryById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<CountryDto>());
    }
}