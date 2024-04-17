using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Data.Requests;
using OMS.WMS.Company.Service.Command.Address;
using OMS.WMS.Company.Service.Command.BankBranch;
using OMS.WMS.Company.Service.Command.BusinessHours;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Query.BankBranch;
using OMS.WMS.Company.Service.Query.BankDetail;
using OMS.WMS.Company.Service.Query.Company;
using OMS.WMS.Company.Service.Query.Contacts;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BankBranchController : ControllerBase
{
    private readonly IMediator _mediator;
    public BankBranchController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [HttpPost, Route("CreateBankBranch")]
    public async Task<IActionResult> CreateBankBranch(BuildingBlocks.Domain.Models.BankBranchDto model)
    {
        var response = await _mediator.Send(new CreateBankBranchCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateBankBranch")]
    public async Task<IActionResult> UpdateBankBranch(BuildingBlocks.Domain.Models.BankBranchDto model)
    {
        var response = await _mediator.Send(new UpdateBankBranchCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetBankBranchById/{Id}")]
    public async Task<IActionResult> GetBankBranchById(int Id)
    {
        var response = await _mediator.Send(new GetBankBranchByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetBankBranchesByBankId/{bankId}")]
    public async Task<IActionResult> GetBankBranchesByBankId(int bankId)
    {
        var response = await _mediator.Send(new GetBankBranchesByBankIdQuery(bankId));
        return StatusCode(response.ResponseCode, response);
    }
}
