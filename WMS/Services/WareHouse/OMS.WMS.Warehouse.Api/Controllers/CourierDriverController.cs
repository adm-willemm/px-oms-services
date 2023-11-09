using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.WareHouse.Service.Commands.CourierDrivers;
using OMS.WMS.WareHouse.Service.Query.CourierDrivers;
using Swashbuckle.AspNetCore.Annotations;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CourierDriverController : ControllerBase
{
    private readonly IMediator _mediator;
    public CourierDriverController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(201, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpPost, Route("CreateCourierDriver")]
    public async Task<IActionResult> CreateCourierDriver(CourierDriverDto courierDriverDto)
    {
        var response = await _mediator.Send(new CreateCourierDriverCommand(courierDriverDto));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [HttpGet, Route("GetCourierDriversByCompanyId/{companyId}")]
    public async Task<IActionResult> GetCourierDriversByCompanyId([FromQuery] PaginationModel paginationModel, Guid companyId)
    {
        var response = await _mediator.Send(new GetCourierDriverByCompanyIdQuery(paginationModel, companyId));
        return StatusCode(response.ResponseCode, response);
    }
}
