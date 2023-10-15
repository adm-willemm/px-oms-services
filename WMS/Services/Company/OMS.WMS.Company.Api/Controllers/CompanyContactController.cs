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
    [HttpPost, Route("CreateCompanyContactPerson/{companyId}")]
    public async Task<IActionResult> CreateCompanyContactPerson(CreateCompanyContactPersonRequest createCompanyContactPersonRequest, Guid companyId)
    {
        var response = await _mediator.Send(new CreateCompanyContactPersonCommand(createCompanyContactPersonRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyContactPerson/{companyId}")]
    public async Task<IActionResult> UpdateCompanyContactPerson(UpdateCompanyContactPersonRequest updateCompanyContactPersonRequest, Guid companyId)
    {
        var response = await _mediator.Send(new UpdateCompanyContactPersonCommand(updateCompanyContactPersonRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("GetAllCompanyContacts/{companyId}")]
    public async Task<IActionResult> GetAllCompanyContacts(Guid companyId)
    {
        var response = await _mediator.Send(new GetAllCompanyContactsQuery(companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}
