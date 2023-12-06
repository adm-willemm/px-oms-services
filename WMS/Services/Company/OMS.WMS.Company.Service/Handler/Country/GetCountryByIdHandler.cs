using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Core.Implementation;
using OMS.WMS.Company.Service.Query.Contacts;
using OMS.WMS.Company.Service.Query.General;

namespace OMS.WMS.Company.Service.Handler.Countries;

public class GetCountryByIdHandler : IRequestHandler<GetCountryByIdQuery, OMSResponse>
{
    private readonly ICountryService _countryService;
    public GetCountryByIdHandler(ICountryService countryService)
    {
        _countryService = countryService;
    }

    public async Task<OMSResponse> Handle(GetCountryByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _countryService.GetCountryById(query.countryId);
        return OMSResponse.CustomExistsResponse(response);
    }
}