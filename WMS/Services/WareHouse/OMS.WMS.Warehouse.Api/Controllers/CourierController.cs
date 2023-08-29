using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Warehouse.Data.Requests.Courier;
using OMS.WMS.Warehouse.Data.Requests.Devices;
using OMS.WMS.WareHouse.Service.Commands.Courier;
using OMS.WMS.WareHouse.Service.Commands.Couriers;
using OMS.WMS.WareHouse.Service.Commands.Device;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CourierController : ControllerBase
{
    private readonly IMediator _mediator;
    public CourierController(IMediator mediator)
    {
        _mediator = mediator;  
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateCourier/{companyId}")]
    public async Task<IActionResult> CreateCourier(CreateCourierRequest createCourierRequest, Guid companyId)
    {
        var response = await _mediator.Send(new CreateCourierCommand(createCourierRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCourier/{companyId}")]
    public async Task<IActionResult> UpdateCourier(UpdateCourierRequest updateCourierRequest, Guid companyId)
    {
        var response = await _mediator.Send(new UpdateCourierCommand(updateCourierRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}