using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Data.Requests.Companies;
using OMS.WMS.Company.Service.Command.Company;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CompanyController : ControllerBase
{
    private readonly IMediator _mediator;
    public CompanyController(IMediator mediator) => _mediator = mediator;
    
    [HttpGet, Route("GetCompanies")]
    public async Task<IActionResult> GetCompanies([FromQuery] GetCompanyFilter filters, int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetAllCompaniesQuery(page, pageSize, filters));
        return StatusCode(response.ResponseCode, response);
    }
   
    [HttpGet, Route("GetCompanyByRegistrationId/{registrationId}")]
    public async Task<IActionResult> GetCompanyByRegistrationId(string registrationId)
    {
        var response = await _mediator.Send(new GetCompanyByRegistrationIdQuery(registrationId));
        return StatusCode(response.ResponseCode, response);
    }
    
    [HttpGet, Route("GetCompanyById/{id}")]
    public async Task<IActionResult> GetCompanyById(Guid id)
    {
        var response = await _mediator.Send(new GetCompanyByIdQuery(id));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")] 
    [HttpPost, Route("CreateCompany")]
    public async Task<IActionResult> CreateCompany(CreateCompanyRequest createCompanyRequest)
    {
        var response = await _mediator.Send(new CreateCompanyCommand(createCompanyRequest));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyBranch")]
    public async Task<IActionResult> CreateCompanyBranch(CreateCompanyBranchRequest createCompanyBranchRequest)
    {
        var response = await _mediator.Send(new CreateCompanyBranchCommand(createCompanyBranchRequest));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyStatus")]
    public async Task<IActionResult> DisableCompany(DisableCompanyRequest disableCompanyRequest)
    {
        var response = await _mediator.Send(new DisableCompanyCommand(disableCompanyRequest));
        return StatusCode(response.ResponseCode, response);
    }          

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompany")]
    public async Task<IActionResult> UpdateCompany(Data.Requests.Companies.Company updateCompanyRequest)
    {
        var response = await _mediator.Send(new UpdateCompanyCommand(updateCompanyRequest));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyBranch")]
    public async Task<IActionResult> UpdateCompanyBranch(UpdateCompanyBranchRequest updateCompanyBranchRequest)
    {
        var response = await _mediator.Send(new UpdateCompanyBranchCommand(updateCompanyBranchRequest));
        return StatusCode(response.ResponseCode, response);
    }    

    [HttpGet, Route("GetCompanyTypes")]
    public async Task<IActionResult> GetCompanyTypes()
    {
        var response = await _mediator.Send(new GetCompanyTypesQuery());
        return StatusCode(response.ResponseCode, response);
    }
   
    [HttpGet, Route("ExportCompany")]
    public async Task<IActionResult> ExportCompany([FromQuery]GetCompanyFilter getCompanyFilter, int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new ExportCompanyCsvQuery(page, pageSize, getCompanyFilter));
        return File(response.Content, response.ContentType, response.FileName);
    }
}