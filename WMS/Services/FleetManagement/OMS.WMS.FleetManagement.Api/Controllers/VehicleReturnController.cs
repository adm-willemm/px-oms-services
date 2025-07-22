using Azure;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.FleetManagement.Data;
using OMS.WMS.FleetManagement.Data.Requests;
using OMS.WMS.FleetManagement.Service.Commands;
using OMS.WMS.FleetManagement.Service.Commands.Vehicles;
using OMS.WMS.FleetManagement.Service.Commands.VehiclesReturn;
using OMS.WMS.FleetManagement.Service.Query.Vehicles;
using OMS.WMS.FleetManagement.Service.Query.VehiclesReturn;
using Swashbuckle.AspNetCore.Annotations;

namespace OMS.WMS.FleetManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleReturnController : ControllerBase
    {
        private readonly IMediator _mediator;
        public VehicleReturnController(IMediator mediator) => _mediator = mediator;

        [HttpPost, Route("GetAllVehiclesReturn")]
        public async Task<IActionResult> GetAllVehiclesReturn([FromBody] GetVehiclesReturnRequest request)
        {
            var response = await _mediator.Send(new GetAllVehiclesReturnQuery(request.Pagination, request.Filter));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [SwaggerResponse(200, type: typeof(OMSResponse))]
        [SwaggerResponse(404, type: typeof(OMSResponse))]
        [HttpGet, Route("GetVehicleReturnById/{vehicleReturnId}")]
        public async Task<IActionResult> GetVehicleReturnById(Guid vehicleReturnId)
        {
            var response = await _mediator.Send(new GetVehicleReturnByIdQuery(vehicleReturnId));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [SwaggerResponse(201, type: typeof(OMSResponse))]
        [SwaggerResponse(404, type: typeof(OMSResponse))]
        [SwaggerResponse(500, type: typeof(OMSResponse))]
        [HttpPost, Route("CreateVehicleReturn")]
        public async Task<IActionResult> CreateVehicleReturn(VehicleReturnDto vehicleReturnDto)
        {
            var response = await _mediator.Send(new CreateVehicleReturnCommand(vehicleReturnDto));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [SwaggerResponse(200, type: typeof(OMSResponse))]
        [SwaggerResponse(404, type: typeof(OMSResponse))]
        [SwaggerResponse(500, type: typeof(OMSResponse))]
        [HttpPatch, Route("UpdateVehicleReturn")]
        public async Task<IActionResult> UpdateVehicleReturn(VehicleReturnDto vehicleReturnDto)
        {
            var response = await _mediator.Send(new UpdateVehicleReturnCommand(vehicleReturnDto));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpDelete, Route("SoftDeleteVehicleReturn/{vehicleReturnId}/modifiedById/{modifiedById}")]
        public async Task<IActionResult> SoftDeleteVehicleReturn(Guid vehicleReturnId, Guid modifiedById)
        {
            var response = await _mediator.Send(new SoftDeleteVehicleReturnCommand(vehicleReturnId, modifiedById));
            return StatusCode(response.ResponseCode, response);
        }
    }
}
