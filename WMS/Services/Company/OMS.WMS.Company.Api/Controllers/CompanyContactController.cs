using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Service.Command.Company;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CompanyContactController : ControllerBase
{
    private readonly IMediator _mediator;
    public CompanyContactController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyContactPerson")]
    public async Task<IActionResult> CreateCompanyContactPerson(BuildingBlocks.Domain.Models.CompanyContactPersonDto model)
    {
        var response = await _mediator.Send(new CreateCompanyContactPersonCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyContactPerson")]
    public async Task<IActionResult> UpdateCompanyContactPerson(BuildingBlocks.Domain.Models.CompanyContactPersonDto updateCompanyContactPersonRequest)
    {
        var response = await _mediator.Send(new UpdateCompanyContactPersonCommand(updateCompanyContactPersonRequest));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllCompanyContacts/{companyId}")]
    public async Task<IActionResult> GetAllCompanyContacts(Guid companyId)
    {
        var response = await _mediator.Send(new GetAllCompanyContactsQuery(companyId));
        return StatusCode(response.ResponseCode, response);
    }
}
