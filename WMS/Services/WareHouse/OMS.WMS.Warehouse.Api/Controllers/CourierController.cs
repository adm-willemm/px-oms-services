using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Warehouse.Data.Models.Requests.CourierDrivers;
using OMS.WMS.Warehouse.Data.Models.Requests.Couriers;
using OMS.WMS.WareHouse.Service.Commands.Courier;
using OMS.WMS.WareHouse.Service.Commands.CourierDrivers;
using OMS.WMS.WareHouse.Service.Commands.Couriers;
using OMS.WMS.WareHouse.Service.Query.CourierDrivers;
using OMS.WMS.WareHouse.Service.Query.Couriers;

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

    [Produces("application/json")]
    [HttpGet, Route("GetCourierByCompanyId/{companyId}")]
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

    [Produces("application/json")]
    [HttpPost, Route("CreateCourierDriver/{companyId}")]
    public async Task<IActionResult> CreateCourierDriver(CreateCourierDriverRequest createCourierDriverRequest, Guid companyId)
    {
        var response = await _mediator.Send(new CreateCourierDriverCommand(createCourierDriverRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpGet, Route("GetCourierDriversByCompanyId/{companyId}")]
    public async Task<IActionResult> GetCourierDriversByCompanyId(Guid companyId)
    {
        var response = await _mediator.Send(new GetCourierDriverByCompanyIdQuery(companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateCourierDriverStatus/{companyId}")]
    public async Task<IActionResult> UpdateCourierDriverStatus(UpdateCourierDriverStatusRequest updateCourierDriverStatusRequest, Guid companyId)
    {
        var response = await _mediator.Send(new UpdateCourierDriverStatusCommand(updateCourierDriverStatusRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}