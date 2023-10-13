using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Data.Requests.Companies;
using OMS.WMS.Company.Service.Command.Company;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CompanyAddressController : ControllerBase
{
    private readonly IMediator _mediator;
    public CompanyAddressController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyAddress/{companyId}")]
    public async Task<IActionResult> CreateCompanyAddress(CreateCompanyAddressRequest createCompanyAddressRequest, Guid companyId)
    {
        var response = await _mediator.Send(new CreateCompanyAddressCommand(createCompanyAddressRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyAddress/{companyId}")]
    public async Task<IActionResult> UpdateCompanyAddress(UpdateCompanyAddressRequest updateCompanyAddressRequest, Guid companyId)
    {
        var response = await _mediator.Send(new UpdateCompanyAddressCommand(updateCompanyAddressRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("GetAllCompanyAddressesByCompanyId/{companyId}")]
    public async Task<IActionResult> GetAllCompanyAddressesByCompanyId(Guid companyId)
    {
        var response = await _mediator.Send(new GetAllCompanyAddressesByCompanyIdQuery(companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}
