using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Data.Requests.Companies;
using OMS.WMS.Company.Service.Command.Company;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CompanyContactController : ControllerBase
{
    private readonly IMediator _mediator;
    public CompanyContactController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyContactPerson")]
    public async Task<IActionResult> CreateCompanyContactPerson(CreateCompanyContactPersonRequest createCompanyContactPersonRequest)
    {
        var response = await _mediator.Send(new CreateCompanyContactPersonCommand(createCompanyContactPersonRequest));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyContactPerson")]
    public async Task<IActionResult> UpdateCompanyContactPerson(UpdateCompanyContactPersonRequest updateCompanyContactPersonRequest)
    {
        var response = await _mediator.Send(new UpdateCompanyContactPersonCommand(updateCompanyContactPersonRequest));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("GetAllCompanyContacts/{companyId}")]
    public async Task<IActionResult> GetAllCompanyContacts(Guid companyId)
    {
        var response = await _mediator.Send(new GetAllCompanyContactsQuery(companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}
