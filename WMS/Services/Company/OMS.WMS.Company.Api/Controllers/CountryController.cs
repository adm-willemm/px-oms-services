using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Service.Query.Contacts;
using OMS.WMS.Company.Service.Query.General;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CountryController : ControllerBase
{
    private readonly IMediator _mediator;
    public CountryController(IMediator mediator) => _mediator = mediator;


    [HttpGet, Route("GetCountryById/{countryId}")]
    public async Task<IActionResult> GetCountryById(int countryId)
    {
        var response = await _mediator.Send(new GetCountryByIdQuery(countryId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCountries")]
    public async Task<IActionResult> GetCountries()
    {
        var response = await _mediator.Send(new GetCountriesQuery());
        return StatusCode(response.ResponseCode, response);
    }
}