using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.WareHouse.Service.Commands.Courier;
using OMS.WMS.WareHouse.Service.Commands.Couriers;
using OMS.WMS.WareHouse.Service.Query.Couriers;
using Swashbuckle.AspNetCore.Annotations;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CourierController : ControllerBase
{
    private readonly IMediator _mediator;
    public CourierController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [SwaggerResponse(201, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpPost, Route("CreateCourier")]
    public async Task<IActionResult> CreateCourier([FromBody, SwaggerParameter(Required = true)]CourierDto courierDto)
    {
        var response = await _mediator.Send(new CreateCourierCommand(courierDto));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpPatch, Route("UpdateCourier")]
    public async Task<IActionResult> UpdateCourier(CourierDto courierDto)
    {
        var response = await _mediator.Send(new UpdateCourierCommand(courierDto));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [HttpGet, Route("GetCourierByCompanyId")]
    public async Task<IActionResult> GetCourierByCompanyId(Guid companyId)
    {
        var response = await _mediator.Send(new GetCourierByCompanyIdQuery(companyId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [HttpGet, Route("GetAllCouriers")]
    public async Task<IActionResult> GetAllCouriers([FromQuery] PaginationModel paginationModel)
    {
        var response = await _mediator.Send(new GetAllCouriersQuery(paginationModel));
        return StatusCode(response.ResponseCode, response);
    }       
}