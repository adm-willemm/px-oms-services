using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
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
    [HttpGet, Route("GetCompanies/{page}/{pageSize}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CompanyDto>))]
    public async Task<IActionResult> GetCompanies(int page, int pageSize, [FromQuery] GetCompanyFilter filters)
    {
        var response = await _mediator.Send(new GetAllCompaniesQuery(page, pageSize, filters));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetCompanyByRegistrationId/{registrationId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CompanyDto))]
    public async Task<IActionResult> GetCompanyByRegistrationId(string registrationId)
    {
        var response = await _mediator.Send(new GetCompanyByRegistrationIdQuery(registrationId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetCompanyById/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CompanyDto))]
    public async Task<IActionResult> GetCompanyById(Guid id)
    {
        var response = await _mediator.Send(new GetCompanyByIdQuery(id));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCompany")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CompanyDto))]
    public async Task<IActionResult> CreateCompany(CreateCompanyRequest createCompanyRequest)
    {
        var response = await _mediator.Send(new CreateCompanyCommand(createCompanyRequest));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyBranch/{companyId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CompanyDto))]
    public async Task<IActionResult> CreateCompanyBranch(CreateCompanyBranchRequest createCompanyBranchRequest, Guid companyId)
    {
        var response = await _mediator.Send(new CreateCompanyBranchCommand(createCompanyBranchRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyStatus/{companyId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CompanyDto))]
    public async Task<IActionResult> DisableCompany(DisableCompanyRequest disableCompanyRequest, Guid companyId)
    {
        var response = await _mediator.Send(new DisableCompanyCommand(disableCompanyRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyAddress/{companyId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CompanyAddressDto))]
    public async Task<IActionResult> CreateCompanyAddress(CreateCompanyAddressRequest createCompanyAddressRequest, Guid companyId)
    {
        var response = await _mediator.Send(new CreateCompanyAddressCommand(createCompanyAddressRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyAddress/{companyId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CompanyAddressDto))]
    public async Task<IActionResult> UpdateCompanyAddress(UpdateCompanyAddressRequest updateCompanyAddressRequest, Guid companyId)
    {
        var response = await _mediator.Send(new UpdateCompanyAddressCommand(updateCompanyAddressRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyContactPerson/{companyId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CompanyContactPersonDto))]
    public async Task<IActionResult> CreateCompanyContactPerson(CreateCompanyContactPersonRequest createCompanyContactPersonRequest, Guid companyId)
    {
        var response = await _mediator.Send(new CreateCompanyContactPersonCommand(createCompanyContactPersonRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyContactPerson/{companyId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CompanyContactPersonDto))]
    public async Task<IActionResult> UpdateCompanyContactPerson(UpdateCompanyContactPersonRequest updateCompanyContactPersonRequest, Guid companyId)
    {
        var response = await _mediator.Send(new UpdateCompanyContactPersonCommand(updateCompanyContactPersonRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompany/{companyId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CompanyDto))]
    public async Task<IActionResult> UpdateCompany(UpdateCompanyRequest updateCompanyRequest, Guid companyId)
    {
        var response = await _mediator.Send(new UpdateCompanyCommand(updateCompanyRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyBranch/{companyId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CompanyDto))]
    public async Task<IActionResult> UpdateCompanyBranch(UpdateCompanyBranchRequest updateCompanyBranchRequest, Guid companyId)
    {
        var response = await _mediator.Send(new UpdateCompanyBranchCommand(updateCompanyBranchRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CompanyAddressDto>))]
    [HttpGet, Route("GetAllCompanyAddressesByCompanyId/{companyId}")]
    public async Task<IActionResult> GetAllCompanyAddressesByCompanyId(Guid companyId)  
    {
        var response = await _mediator.Send(new GetAllCompanyAddressesByCompanyIdQuery(companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
        
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CompanyContactPersonDto>))]
    [HttpGet, Route("GetAllCompanyContacts/{companyId}")]
    public async Task<IActionResult> GetAllCompanyContacts(Guid companyId)
    {
        var response = await _mediator.Send(new GetAllCompanyContactsQuery(companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CompanyTypeDto>))]
    [HttpGet, Route("GetCompanyTypes")]
    public async Task<IActionResult> GetCompanyTypes()
    {
        var response = await _mediator.Send(new GetCompanyTypesQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}