using BuildingBlocks.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Retailer.Data.Requests.Companies;
using OMS.WMS.Retailer.Data.Responses.Companies;
using OMS.WMS.Retailer.Service.Command.Company;
using OMS.WMS.Retailer.Service.Query.Company;
using OMS.WMS.Retailer.Service.Query.CompanyUtilities;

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

    [ProducesResponseType(typeof(CompanyProfileListResponse), StatusCodes.Status200OK)]
    [HttpGet, Route("GetCompanies")]
    public async Task<IActionResult> GetCompanies([FromQuery] GetCompanyFilter filters, int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetAllCompaniesQuery(page, pageSize, filters));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [ProducesResponseType(typeof(CompanyProfileResponse), StatusCodes.Status200OK)]
    [HttpGet, Route("GetCompanyByRegistrationId/{registrationId}")]
    public async Task<IActionResult> GetCompanyByRegistrationId(string registrationId)
    {
        var response = await _mediator.Send(new GetCompanyByRegistrationIdQuery(registrationId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [ProducesResponseType(typeof(CompanyProfileResponse), StatusCodes.Status200OK)]
    [HttpGet, Route("GetCompanyById/{id}")]
    public async Task<IActionResult> GetCompanyById(Guid id)
    {
        var response = await _mediator.Send(new GetCompanyByIdQuery(id));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCompany")]
    public async Task<IActionResult> CreateCompany(CreateCompanyRequest createCompanyRequest)
    {
        var response = await _mediator.Send(new CreateCompanyCommand(createCompanyRequest));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyBranch/{companyId}")]
    public async Task<IActionResult> CreateCompanyBranch(CreateCompanyBranchRequest createCompanyBranchRequest, Guid companyId)
    {
        var response = await _mediator.Send(new CreateCompanyBranchCommand(createCompanyBranchRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyStatus/{companyId}")]
    public async Task<IActionResult> DisableCompany(DisableCompanyRequest disableCompanyRequest, Guid companyId)
    {
        var response = await _mediator.Send(new DisableCompanyCommand(disableCompanyRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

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

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompany/{companyId}")]
    public async Task<IActionResult> UpdateCompany(UpdateCompanyRequest updateCompanyRequest, Guid companyId)
    {
        var response = await _mediator.Send(new UpdateCompanyCommand(updateCompanyRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyBranch/{companyId}")]
    public async Task<IActionResult> UpdateCompanyBranch(UpdateCompanyBranchRequest updateCompanyBranchRequest, Guid companyId)
    {
        var response = await _mediator.Send(new UpdateCompanyBranchCommand(updateCompanyBranchRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("GetAllCompanyAddressesByCompanyId/{companyId}")]
    [ProducesResponseType(typeof(CompanyAddressesResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllCompanyAddressesByCompanyId(Guid companyId)
    {
        var response = await _mediator.Send(new GetAllCompanyAddressesByCompanyIdQuery(companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("GetAllCompanyContacts/{companyId}")]     
    public async Task<IActionResult> GetAllCompanyContacts(Guid companyId)
    {
        var response = await _mediator.Send(new GetAllCompanyContactsQuery(companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("GetCompanyTypes")]
    public async Task<IActionResult> GetCompanyTypes()
    {
        var response = await _mediator.Send(new GetCompanyTypesQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("GetRoutes")]
    public async Task<IActionResult> GetRoutes()
    {
        var response = await _mediator.Send(new GetRoutesQuery());
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [HttpGet, Route("ExportCompany")]
    public async Task<IActionResult> ExportCompany([FromQuery]GetCompanyFilter getCompanyFilter, int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new ExportCompanyCsvQuery(page, pageSize, getCompanyFilter));
        return File(response.Content, response.ContentType, response.FileName);
    }
}