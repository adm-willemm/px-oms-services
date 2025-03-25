using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Data.Requests;
using OMS.WMS.Company.Service.Command.Address;
using OMS.WMS.Company.Service.Command.BusinessHours;
using OMS.WMS.Company.Service.Command.Contacts;
using OMS.WMS.Company.Service.Query.BankDetail;
using OMS.WMS.Company.Service.Query.Company;
using OMS.WMS.Company.Service.Query.Contacts;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BusinessHourController : ControllerBase
{
    private readonly IMediator _mediator;
    public BusinessHourController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [HttpPost, Route("CreateCompanyBusinessHour")]
    public async Task<IActionResult> CreateCompanyBusinessHour(BuildingBlocks.Domain.Models.CompanyBusinessHourDto model)
    {
        var response = await _mediator.Send(new CreateCompanyBusinessHourCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCompanyBusinessHour")]
    public async Task<IActionResult> UpdateCompanyBusinessHour(BuildingBlocks.Domain.Models.CompanyBusinessHourDto model)
    {
        var response = await _mediator.Send(new UpdateCompanyBusinessHourCommand(model));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCompanyBusinessHourById/{Id}")]
    public async Task<IActionResult> GetCompanyBusinessHourById(int Id)
    {
        var response = await _mediator.Send(new GetCompanyBusinessHourByIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCompanyBusinessHoursByCompanyId/{Id}")]
    public async Task<IActionResult> GetCompanyBusinessHoursByCompanyId(Guid Id)
    {
        var response = await _mediator.Send(new GetCompanyBusinessHoursByCompanyIdQuery(Id));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetCompanyBusinessHourByCompanyIdAndBusinessDayId/{companyId}/businessDay/{dayId}")]
    public async Task<IActionResult> GetCompanyBusinessHourByCompanyIdAndBusinessDayId(Guid companyId, int dayId)
    {
        var response = await _mediator.Send(new GetCompanyBusinessHourByCompanyIdAndBusinessDayIdQuery(companyId, dayId));
        return StatusCode(response.ResponseCode, response);
    }

}
