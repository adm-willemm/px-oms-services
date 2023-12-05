using BuildingBlocks.Domain.Constants;
using Microsoft.AspNetCore.Mvc;


namespace OMS.WMS.Company.Api.Controllers;

using Data.Requests;
using OMS.WMS.Company.Service.Command.BankDetail;
using OMS.WMS.Company.Service.Query.BankDetail;
using Service.Command.BankDetail;
using Service.Query.BankDetail;
using Utilities.Service.Extensions;

[Route("api/[controller]")]
[ApiController]
public class CompanyBankDetailController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    public CompanyBankDetailController(
                    IMediator mediator,
                    IConfiguration configuration)
    {
        _mediator = mediator;
        _configuration = configuration;
    }


    [HttpPost, Route("GetCompanyBankDetails")]
    public async Task<IActionResult> GetCompanyBankDetails([FromBody] GetCompanyBankDetailsRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetAllCompanyBankDetailsQuery(request.Pagination, request.Filter), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCompanyBankDetailsByCompanyId/{companyId}")]
    public async Task<IActionResult> GetCompanyBankDetailsByCompanyId(Guid companyId)
    {
        var response = await _mediator.Send(new GetAllCompanyBankDetailsByCompanyIdQuery(companyId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCompanyBankDetailById/{id}")]
    public async Task<IActionResult> GetCompanyBankDetailById(Guid id)
    {
        var response = await _mediator.Send(new GetCompanyBankDetailByIdQuery(id));
        return StatusCode(response.ResponseCode, response);
    }
    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyBankDetail")]
    public async Task<IActionResult> CreateCompanyBankDetail(BuildingBlocks.Domain.Models.CompanyBankDetailDto model)
    {
        var response = await _mediator.Send(new CreateCompanyBankDetailCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyBankDetail")]
    public async Task<IActionResult> UpdateCompanyBankDetail(BuildingBlocks.Domain.Models.CompanyBankDetailDto model)
    {
        var response = await _mediator.Send(new UpdateCompanyBankDetailCommand(model));
        return StatusCode(response.ResponseCode, response);
    }


    [HttpGet, Route("ExportCompanyBankDetail")]
    public async Task<IActionResult> ExportCompanyBankDetail([FromQuery] GetCompanyBankDetailsRequest request)
    {
        var response = await _mediator.Send(new ExportCompanyBankDetailCsvQuery(request.Pagination, request.Filter));
        return File(response.Content, response.ContentType, response.FileName);
    }

    [HttpGet, Route("ExportBank")]
    public async Task<IActionResult> ExportBank([FromQuery] GetBanksRequest request)
    {
        var response = await _mediator.Send(new ExportBankCsvQuery(request.Pagination, request.Filter));
        return File(response.Content, response.ContentType, response.FileName);
    }

    [HttpPost, Route("GetBanks")]
    public async Task<IActionResult> GetBanks([FromBody] GetBanksRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new GetAllBanksQuery(request.Pagination, request.Filter), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllActiveBanks")]
    public async Task<IActionResult> GetAllActiveBanks()
    {
        var response = await _mediator.Send(new GetAllActiveBanksQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllBankBranchsByBankId/{bankId}")]
    public async Task<IActionResult> GetAllBankBranchsByBankId(int bankId)
    {
        var response = await _mediator.Send(new GetAllBankBranchesByBankIdQuery(bankId));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetBankAccountTypes")]
    public async Task<IActionResult> GetBankAccountTypes()
    {
        var response = await _mediator.Send(new GetAllBankAccountTypesQuery());
        return StatusCode(response.ResponseCode, response);
    }
}