using BuildingBlocks.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.WareHouse.Service.Commands.CourierDrivers;
using OMS.WMS.WareHouse.Service.Query.CourierDrivers;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CourierDriverController : ControllerBase
{
    private readonly IMediator _mediator;
    public CourierDriverController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [HttpPost, Route("CreateCourierDriver")]
    public async Task<IActionResult> CreateCourierDriver(CourierDriverDto courierDriverDto)
    {
        var response = await _mediator.Send(new CreateCourierDriverCommand(courierDriverDto));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetCourierDriversByCompanyId/{companyId}")]
    public async Task<IActionResult> GetCourierDriversByCompanyId([FromQuery] PaginationModel paginationModel, Guid companyId)
    {
        var response = await _mediator.Send(new GetCourierDriverByCompanyIdQuery(paginationModel, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}
