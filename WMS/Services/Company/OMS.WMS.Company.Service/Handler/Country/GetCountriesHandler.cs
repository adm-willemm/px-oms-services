
namespace OMS.WMS.Company.Service.Handler.Countries;

using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Query.BankDetail;
using OMS.WMS.Company.Service.Query.General;

public class GetCountriesHandler : IRequestHandler<GetCountriesQuery, OMSResponse>
{
    private readonly ICountryService _countryService;

    public GetCountriesHandler(ICountryService countryService)
    {
        _countryService = countryService;
    }
    public async Task<OMSResponse> Handle(GetCountriesQuery query, CancellationToken token = default)
    {
        return OMSResponse.CustomExistsResponse(await _countryService.GetCountries(), "Country record/s found!");
    }
}