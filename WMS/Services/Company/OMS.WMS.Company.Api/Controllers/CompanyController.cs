using BuildingBlocks.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Service.Command.Company;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CompanyController : ControllerBase
{
    private readonly IMediator _mediator;
    public CompanyController(IMediator mediator) => _mediator = mediator;

    //[HttpGet, Route("GetCompanies")]
    //public async Task<IActionResult> GetCompanies([FromQuery] GetCompaniesFilter filter, int page = 1, int pageSize = 20)
    //{
    //    var response = await _mediator.Send(new GetAllCompaniesQuery(new PaginationModel { Page = page, PageSize = pageSize }, filter));
    //    return StatusCode(response.ResponseCode, response);
    //}
    [HttpGet, Route("GetCompanies/{page}/{count}/{order}")]
    public async Task<IActionResult> GetCompanies([FromBody] GetCompaniesFilter filter, [FromQuery] int page = 1, [FromQuery] int count = 20, [FromQuery] string order = "", CancellationToken token = default)
    {
        var response = await _mediator.Send(
                                new GetAllCompaniesQuery(
                                            new PaginationModel { Page = page, PageSize = count, SortBy = order }),
                                            filter,
                                            token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCompanyByCKRegNo/{ckRegNo}")]
    public async Task<IActionResult> GetCompanyByCKRegNo(string ckRegNo)
    {
        var response = await _mediator.Send(new GetCompanyByCKRegNoQuery(ckRegNo));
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

    //[Produces("application/json")]
    //[HttpPatch, Route("UpdateCompanyStatus")]
    //public async Task<IActionResult> DisableCompany(DisableCompanyRequest disableCompanyRequest)
    //{
    //    var response = await _mediator.Send(new DisableCompanyCommand(disableCompanyRequest));
    //    return StatusCode(response.ResponseCode, response);
    //}          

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
    public async Task<IActionResult> ExportCompany([FromQuery]GetCompaniesFilter filter, int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new ExportCompanyCsvQuery(new PaginationModel { Page = page, PageSize = pageSize }, filter));
        return File(response.Content, response.ContentType, response.FileName);
    }
}