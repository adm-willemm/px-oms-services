using Azure;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.FleetManagement.Data;
using OMS.WMS.FleetManagement.Data.Requests;
using OMS.WMS.FleetManagement.Service.Commands;
using OMS.WMS.FleetManagement.Service.Commands.VehicleRepair;
using OMS.WMS.FleetManagement.Service.Commands.Vehicles;
using OMS.WMS.FleetManagement.Service.Commands.VehiclesFuel;
using OMS.WMS.FleetManagement.Service.Query.Vehicles;
using OMS.WMS.FleetManagement.Service.Query.VehiclesFuel;
using Swashbuckle.AspNetCore.Annotations;

namespace OMS.WMS.FleetManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleFuelController : ControllerBase
    {
        private readonly IMediator _mediator;
        public VehicleFuelController(IMediator mediator) => _mediator = mediator;

        [HttpPost, Route("GetAllVehiclesFuel")]
        public async Task<IActionResult> GetAllVehiclesFuel([FromBody] GetVehiclesFuelRequest request)
        {
            var response = await _mediator.Send(new GetAllVehiclesFuelQuery(request.Pagination, request.Filter));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [SwaggerResponse(200, type: typeof(OMSResponse))]
        [SwaggerResponse(404, type: typeof(OMSResponse))]
        [HttpGet, Route("GetVehicleFuelById/{vehicleFuelId}")]
        public async Task<IActionResult> GetVehicleFuelById(Guid vehicleFuelId)
        {
            var response = await _mediator.Send(new GetVehicleFuelByIdQuery(vehicleFuelId));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [SwaggerResponse(201, type: typeof(OMSResponse))]
        [SwaggerResponse(404, type: typeof(OMSResponse))]
        [SwaggerResponse(500, type: typeof(OMSResponse))]
        [HttpPost, Route("CreateVehicleFuel")]
        public async Task<IActionResult> CreateVehicleFuel(VehicleFuelDto VehicleFuelDto)
        {
            var response = await _mediator.Send(new CreateVehicleFuelCommand(VehicleFuelDto));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [SwaggerResponse(200, type: typeof(OMSResponse))]
        [SwaggerResponse(404, type: typeof(OMSResponse))]
        [SwaggerResponse(500, type: typeof(OMSResponse))]
        [HttpPatch, Route("UpdateVehicleFuel")]
        public async Task<IActionResult> UpdateVehicleFuel(VehicleFuelDto VehicleFuelDto)
        {
            var response = await _mediator.Send(new UpdateVehicleFuelCommand(VehicleFuelDto));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpDelete, Route("SoftDeleteVehicleFuel/{vehicleFuelId}/modifiedById/{modifiedById}")]
        public async Task<IActionResult> SoftDeleteVehicleFuel(Guid vehicleFuelId, Guid modifiedById)
        {
            var response = await _mediator.Send(new SoftDeleteVehicleFuelCommand(vehicleFuelId, modifiedById));
            return StatusCode(response.ResponseCode, response);
        }
    }
}
