using Azure;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.FleetManagement.Data;
using OMS.WMS.FleetManagement.Data.Requests;
using OMS.WMS.FleetManagement.Service.Commands;
using OMS.WMS.FleetManagement.Service.Commands.Vehicles;
using OMS.WMS.FleetManagement.Service.Commands.VehiclesAllocation;
using OMS.WMS.FleetManagement.Service.Query.Vehicles;
using OMS.WMS.FleetManagement.Service.Query.VehiclesAllocation;
using Swashbuckle.AspNetCore.Annotations;

namespace OMS.WMS.FleetManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleAllocationController : ControllerBase
    {
        private readonly IMediator _mediator;
        public VehicleAllocationController(IMediator mediator) => _mediator = mediator;

        [HttpPost, Route("GetAllVehiclesAllocation")]
        public async Task<IActionResult> GetAllVehiclesAllocation([FromBody] GetVehiclesAllocationRequest request)
        {
            var response = await _mediator.Send(new GetAllVehiclesAllocationQuery(request.Pagination, request.Filter));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [SwaggerResponse(200, type: typeof(OMSResponse))]
        [SwaggerResponse(404, type: typeof(OMSResponse))]
        [HttpGet, Route("GetVehicleAllocationById/{vehicleAllocationId}")]
        public async Task<IActionResult> GetVehicleAllocationById(Guid vehicleAllocationId)
        {
            var response = await _mediator.Send(new GetVehicleAllocationByIdQuery(vehicleAllocationId));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [SwaggerResponse(201, type: typeof(OMSResponse))]
        [SwaggerResponse(404, type: typeof(OMSResponse))]
        [SwaggerResponse(500, type: typeof(OMSResponse))]
        [HttpPost, Route("CreateVehicleAllocation")]
        public async Task<IActionResult> CreateVehicleAllocation(VehicleAllocationDto VehicleAllocationDto)
        {
            var response = await _mediator.Send(new CreateVehicleAllocationCommand(VehicleAllocationDto));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [SwaggerResponse(200, type: typeof(OMSResponse))]
        [SwaggerResponse(404, type: typeof(OMSResponse))]
        [SwaggerResponse(500, type: typeof(OMSResponse))]
        [HttpPatch, Route("UpdateVehicleAllocation")]
        public async Task<IActionResult> UpdateVehicleAllocation(VehicleAllocationDto VehicleAllocationDto)
        {
            var response = await _mediator.Send(new UpdateVehicleAllocationCommand(VehicleAllocationDto));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpDelete, Route("SoftDeleteVehicleAllocation/{vehicleAllocationId}/modifiedById/{modifiedById}")]
        public async Task<IActionResult> SoftDeleteVehicleAllocation(Guid vehicleAllocationId, Guid modifiedById)
        {
            var response = await _mediator.Send(new SoftDeleteVehicleAllocationCommand(vehicleAllocationId, modifiedById));
            return StatusCode(response.ResponseCode, response);
        }
    }
}
