using BuildingBlocks.Domain.Constants;
using Microsoft.AspNetCore.Mvc;


namespace OMS.WMS.Company.Api.Controllers;

using Data.Requests;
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


    [HttpPost("UploadDocument")]
    public async Task<IActionResult> UploadDocument([FromForm] Utilities.Service.Models.DocumentStorageRequest request)
    {
        request.StorageContext = "companies";
        //  todo:   validate - reference-id is not empty & also storage-context to be one of the two supported types(dir-paths)!
        //  build root path for ../docs-root-path/companies/{company-id}/
        request.RootPath = request.ReferenceId.EnsureDirPathExists(_configuration.GetValue<string>("docs-root-path"), request.StorageContext.Trim().ToLower());
        var response = await _mediator.Send(new Utilities.Service.Infrastructure.Commands.UploadDocumentCommand(request) { });

        return StatusCode(ApiStatusConstants.OK, response);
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
   
    [HttpGet, Route("ExportCompany")]
    public async Task<IActionResult> ExportCompany([FromQuery]GetCompaniesRequest request)
    {
        var response = await _mediator.Send(new ExportCompanyCsvQuery(request.Pagination, request.Filter));
        return File(response.Content, response.ContentType, response.FileName);
    }
}