using BuildingBlocks.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.WareHouse.Service.Commands.Courier;
using OMS.WMS.WareHouse.Service.Commands.Couriers;
using OMS.WMS.WareHouse.Service.Query.Couriers;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CourierController : ControllerBase
{
    private readonly IMediator _mediator;
    public CourierController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [HttpPost, Route("CreateCourier")]
    public async Task<IActionResult> CreateCourier(CourierDto courierDto)
    {
        var response = await _mediator.Send(new CreateCourierCommand(courierDto));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCourier")]
    public async Task<IActionResult> UpdateCourier(CourierDto courierDto)
    {
        var response = await _mediator.Send(new UpdateCourierCommand(courierDto));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetCourierByCompanyId")]
    public async Task<IActionResult> GetCourierByCompanyId(Guid companyId)
    {
        var response = await _mediator.Send(new GetCourierByCompanyIdQuery(companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetAllCouriers")]
    public async Task<IActionResult> GetAllCouriers(int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetAllCouriersQuery(page, pageSize));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }       
}