using BuildingBlocks.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Service.Command.Company;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CompanyAddressController : ControllerBase
{
    private readonly IMediator _mediator;
    public CompanyAddressController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyAddress")]
    public async Task<IActionResult> CreateCompanyAddress(CompanyAddressDto model)
    {
        var response = await _mediator.Send(new CreateCompanyAddressCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyAddress")]
    public async Task<IActionResult> UpdateCompanyAddress(CompanyAddressDto model)
    {
        var response = await _mediator.Send(new UpdateCompanyAddressCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCompanyAddressesByCompanyId/{companyId}")]
    public async Task<IActionResult> GetAllCompanyAddressesByCompanyId(Guid companyId)
    {
        var response = await _mediator.Send(new GetAllCompanyAddressesByCompanyIdQuery(companyId));
        return StatusCode(response.ResponseCode, response);
    }
}
