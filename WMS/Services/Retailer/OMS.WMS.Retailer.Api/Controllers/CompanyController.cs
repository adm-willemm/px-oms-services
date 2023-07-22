using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Retailer.Data.Requests.Companies;
using OMS.WMS.Retailer.Service.Command.Company;
using OMS.WMS.Retailer.Service.Query.Company;

namespace OMS.WMS.Retailer.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CompanyController : ControllerBase
{
    private readonly IMediator _mediator;
    public CompanyController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    [Produces("application/json")]
    [HttpGet, Route("GetCompanies")]
    public async Task<IActionResult> GetCompanies()
    {
        var response = await _mediator.Send(new GetAllCompaniesQuery());
        if (!response.Success)
            return await ResponseHandler.NotFound(response);

        return await ResponseHandler.Success(response);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetCompanyByRegistrationId/{registrationId}")]
    public async Task<IActionResult> GetCompanyByRegistrationId(string registrationId)
    {
        var response = await _mediator.Send(new GetCompanyByRegistrationIdQuery(registrationId));
        if (!response.Success)
            return await ResponseHandler.NotFound(response);

        return await ResponseHandler.Success(response);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetCompanyById/{id}")]
    public async Task<IActionResult> GetCompanyById(Guid id)
    {
        var response = await _mediator.Send(new GetCompanyByIdQuery(id));
        if (!response.Success)
            return await ResponseHandler.NotFound(response);

        return await ResponseHandler.Success(response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCompany")]
    public async Task<IActionResult> CreateCompany(CreateCompanyRequest createCompanyRequest)
    {
        if (!ModelState.IsValid)
            return await ResponseHandler.BadRequest(ModelState);

        var response = await _mediator.Send(new CreateCompanyCommand(createCompanyRequest));

        if (!response.Success)
            return await ResponseHandler.BadRequest(response);

        return await ResponseHandler.Created(response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyBranch")]
    public async Task<IActionResult> CreateCompanyBranch(CreateCompanyBranchRequest createCompanyBranchRequest)
    {
        if (!ModelState.IsValid)
            return await ResponseHandler.BadRequest(ModelState);

        var response = await _mediator.Send(new CreateCompanyBranchCommand(createCompanyBranchRequest));

        return Ok(response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("DisableCompany/{companyId}")]
    public async Task<IActionResult> DisableCompany(DisableCompanyRequest disableCompanyRequest, Guid companyId)
    {
        if (!ModelState.IsValid)
            return await ResponseHandler.BadRequest(ModelState);

        var response = await _mediator.Send(new DisableCompanyCommand(disableCompanyRequest, companyId));

        if (!response.Success)
            return await ResponseHandler.BadRequest(response);

        return await ResponseHandler.Created(response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyAddress/{companyId}")]
    public async Task<IActionResult> CreateCompanyAddress(CreateCompanyAddressRequest createCompanyAddressRequest, Guid companyId)
    {
        if (!ModelState.IsValid)
            return await ResponseHandler.BadRequest(ModelState);

        var response = await _mediator.Send(new CreateCompanyAddressCommand(createCompanyAddressRequest, companyId));

        return Ok(response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyContactPerson/{companyId}")]
    public async Task<IActionResult> CreateCompanyContactPerson(CreateCompanyContactPersonRequest createCompanyContactPersonRequest, Guid companyId)
    {
        if (!ModelState.IsValid)
            return await ResponseHandler.BadRequest(ModelState);

        var response = await _mediator.Send(new CreateCompanyContactPersonCommand(createCompanyContactPersonRequest, companyId));

        return Ok(response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompany/{companyId}")]
    public async Task<IActionResult> UpdateCompany(UpdateCompanyRequest updateCompanyRequest, Guid companyId)
    {
        if (!ModelState.IsValid)
            return await ResponseHandler.BadRequest(ModelState);

        var response = await _mediator.Send(new UpdateCompanyCommand(updateCompanyRequest, companyId));

        return Ok(response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyBranch/{companyId}")]
    public async Task<IActionResult> UpdateCompanyBranch(UpdateCompanyBranchRequest updateCompanyBranchRequest, Guid companyId)
    {
        if (!ModelState.IsValid)
            return await ResponseHandler.BadRequest(ModelState);

        var response = await _mediator.Send(new UpdateCompanyBranchCommand(updateCompanyBranchRequest, companyId));

        return Ok(response);
    }

    [Produces("application/json")]
    [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
    [HttpGet, Route("GetAllCompanyAddressesByCompanyId/{companyId}")]
    public async Task<IActionResult> GetAllCompanyAddressesByCompanyId(Guid companyId)  
    {
        var response = await _mediator.Send(new GetAllCompanyAddressesByCompanyIdQuery(companyId));
        return Ok(response);
    }
}