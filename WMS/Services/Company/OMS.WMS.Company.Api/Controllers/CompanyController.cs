using BuildingBlocks.Domain.Constants;
using Microsoft.AspNetCore.Mvc;


namespace OMS.WMS.Company.Api.Controllers;

using BuildingBlocks.Domain.Models;
using Data.Requests;
using OMS.WMS.Company.Service.Query.Retailer;
using Service.Command.Company;
using Service.Query.Company;
using Utilities.Service.Extensions;

[Route("api/[controller]")]
[ApiController]
public class CompanyController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    public CompanyController(
                    IMediator mediator,
                    IConfiguration configuration)
    {
        _mediator = mediator;
        _configuration = configuration;
    }

    [HttpPost, Route("GetCompanies")]
    public async Task<IActionResult> GetCompanies([FromBody] GetCompaniesRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetAllCompaniesQuery(request.Pagination, request.Filter), token);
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
    public async Task<IActionResult> CreateCompany(BuildingBlocks.Domain.Models.CompanyDto model)
    {
        var response = await _mediator.Send(new CreateCompanyCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyBranch")]
    public async Task<IActionResult> CreateCompanyBranch(BuildingBlocks.Domain.Models.CompanyDto model)
    {
        var response = await _mediator.Send(new CreateCompanyBranchCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompany")]
    public async Task<IActionResult> UpdateCompany(BuildingBlocks.Domain.Models.CompanyDto model)
    {
        var response = await _mediator.Send(new UpdateCompanyCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyBranch")]
    public async Task<IActionResult> UpdateCompanyBranch(BuildingBlocks.Domain.Models.CompanyDto model)
    {
        var response = await _mediator.Send(new UpdateCompanyBranchCommand(model));
        return StatusCode(response.ResponseCode, response);
    }    

    [HttpGet, Route("GetCompanyTypes")]
    public async Task<IActionResult> GetCompanyTypes()
    {
        var response = await _mediator.Send(new GetCompanyTypesQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetBusinessCategories")]
    public async Task<IActionResult> GetBusinessCategories()
    {
        var response = await _mediator.Send(new GetBusinessCategoriesQuery());
        return StatusCode(response.ResponseCode, response);
    }
    [HttpGet, Route("GetCompanyStatuses")]
    public async Task<IActionResult> GetCompanyStatuses()
    {
        var response = await _mediator.Send(new GetCompanyStatusesQuery());
        return StatusCode(response.ResponseCode, response);
    }
    [HttpGet, Route("ExportCompany")]
    public async Task<IActionResult> ExportCompany([FromQuery]GetCompaniesRequest request)
    {
        var response = await _mediator.Send(new ExportCompanyCsvQuery(request.Pagination, request.Filter));
        return File(response.Content, response.ContentType, response.FileName);
    }

    [HttpPost, Route("GetCompanyDocuments")]
    public async Task<IActionResult> GetCompanyDocuments([FromBody] GetCompanyDocumentsRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetAllCompanyDocumentsQuery(request.Pagination, request.Filter), token);
        return StatusCode(response.ResponseCode, response);
    }
    
    [Produces("application/json")]
    [HttpGet, Route("GetCompanyAddresses/{companyId}")]
    public async Task<IActionResult> GetCompanyAddresses(Guid companyId)
    {
        var response = await _mediator.Send(new GetAllCompanyAddressesByCompanyIdQuery(companyId));
        return StatusCode(response.ResponseCode, response);
    }
    
    [Produces("application/json")]
    [HttpPut, Route("{companyId}/UpdateCompanyVatRegNumber/{vatRegNumber}")]
    public async Task<IActionResult> UpdateCompanyVatRegNumber(Guid companyId, string vatRegNumber)
    {
        var response = await _mediator.Send(new UpdateCompanyVatRegNumberCommand(companyId, vatRegNumber));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCompaniesByPersonId/{personId}")]
    public async Task<IActionResult> GetCompaniesByPersonId(Guid personId)
    {
        var response = await _mediator.Send(new GetCompaniesByPersonIdQuery(personId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetPersonCompanysByPersonId/{personId}")]
    public async Task<IActionResult> GetPersonCompanysByPersonId(Guid personId)
    {
        var response = await _mediator.Send(new GetPersonCompanysByPersonIdQuery(personId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyPerson")]
    public async Task<IActionResult> CreateCompanyPerson(Guid companyId, Guid personId)
    {
        var response = await _mediator.Send(new CreateCompanyPersonCommand(companyId, personId));               
        return StatusCode(response.ResponseCode, response);
    }

    [HttpPost, Route("SaveDeltaSync")]
    public async Task<IActionResult> SaveDeltaSync(CompanyDeltaSynchDto dataSync)
    {
        var response = await _mediator.Send(new SaveCompanyDeltaCommand(dataSync));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetSequenceNumbers")]
    public async Task<IActionResult> GetSequenceNumbers()
    {
        var response = await _mediator.Send(new GetSequenceNumbersQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllWHTClassesWHTType")]
    public async Task<IActionResult> GetAllWHTClassesWHTType()
    {
        var response = await _mediator.Send(new GetAllWHTClassesWHTTypeQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCompanyAuditByIdAndVersionId/{id}/versionId/{versionId}")]
    public async Task<IActionResult> GetCompanyAuditByIdAndVersionId(Guid id, int versionId)
    {
        var response = await _mediator.Send(new GetCompanyAuditByIdAndVersionIdQuery(id, versionId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllSuppliers")]
    public async Task<IActionResult> GetAllSuppliers()
    {
        var response = await _mediator.Send(new GetAllSuppliersQuery());
        return StatusCode(response.ResponseCode, response);
    }
}