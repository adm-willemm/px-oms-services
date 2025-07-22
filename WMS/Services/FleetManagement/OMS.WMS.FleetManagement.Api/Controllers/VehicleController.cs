using Azure;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.FleetManagement.Data;
using OMS.WMS.FleetManagement.Data.Requests;
using OMS.WMS.FleetManagement.Service.Commands;
using OMS.WMS.FleetManagement.Service.Commands.Vehicles;
using OMS.WMS.FleetManagement.Service.Commands.VehiclesFuel;
using OMS.WMS.FleetManagement.Service.Query.Vehicles;
using Swashbuckle.AspNetCore.Annotations;

namespace OMS.WMS.FleetManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleController : ControllerBase
    {
        private readonly IMediator _mediator;
        public VehicleController(IMediator mediator) => _mediator = mediator;

        [HttpPost, Route("GetAllVehicles")]
        public async Task<IActionResult> GetAllVehicles([FromBody] GetVehiclesRequest request)
        {
            var response = await _mediator.Send(new GetAllVehiclesQuery(request.Pagination, request.Filter));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [SwaggerResponse(200, type: typeof(OMSResponse))]
        [SwaggerResponse(404, type: typeof(OMSResponse))]
        [HttpGet, Route("GetVehicleById/{vehicleId}")]
        public async Task<IActionResult> GetVehicleById(Guid vehicleId)
        {
            var response = await _mediator.Send(new GetVehicleByIdQuery(vehicleId));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [SwaggerResponse(201, type: typeof(OMSResponse))]
        [SwaggerResponse(404, type: typeof(OMSResponse))]
        [SwaggerResponse(500, type: typeof(OMSResponse))]
        [HttpPost, Route("CreateVehicle")]
        public async Task<IActionResult> CreateVehicle(VehicleDto VehicleDto)
        {
            var response = await _mediator.Send(new CreateVehicleCommand(VehicleDto));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [SwaggerResponse(200, type: typeof(OMSResponse))]
        [SwaggerResponse(404, type: typeof(OMSResponse))]
        [SwaggerResponse(500, type: typeof(OMSResponse))]
        [HttpPatch, Route("UpdateVehicle")]
        public async Task<IActionResult> UpdateVehicle(VehicleDto VehicleDto)
        {
            var response = await _mediator.Send(new UpdateVehicleCommand(VehicleDto));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [SwaggerResponse(200, type: typeof(OMSResponse))]
        [SwaggerResponse(404, type: typeof(OMSResponse))]
        [HttpGet, Route("GetAllActiveVehicle")]
        public async Task<IActionResult> GetAllActiveVehicle()
        {
            var response = await _mediator.Send(new GetAllActiveVehicleQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpDelete, Route("SoftDeleteVehicle/{vehicleId}/modifiedById/{modifiedById}")]
        public async Task<IActionResult> SoftDeleteVehicle(Guid vehicleId, Guid modifiedById)
        {
            var response = await _mediator.Send(new SoftDeleteVehicleCommand(vehicleId, modifiedById));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [SwaggerResponse(200, type: typeof(OMSResponse))]
        [SwaggerResponse(404, type: typeof(OMSResponse))]
        [HttpGet, Route("GetAllAllocatedVehicles")]
        public async Task<IActionResult> GetAllAllocatedVehicle()
        {
            var response = await _mediator.Send(new GetAllAllocatedVehicleQuery());
            return StatusCode(response.ResponseCode, response);
        }
    }
}
