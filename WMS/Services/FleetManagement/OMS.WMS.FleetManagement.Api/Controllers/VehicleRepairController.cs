using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.FleetManagement.Data.Requests;
using OMS.WMS.FleetManagement.Service.Commands.VehiclesAllocation;
using OMS.WMS.FleetManagement.Service.Query.VehiclesAllocation;
using Swashbuckle.AspNetCore.Annotations;
using OMS.WMS.FleetManagement.Service.Query.VehicleRepair;
using OMS.WMS.FleetManagement.Service.Commands.VehicleRepair;

namespace OMS.WMS.FleetManagement.Api.Controllers
{
    public class VehicleRepairController : Controller
    {
        [Route("api/[controller]")]
        [ApiController]
        public class VehicleAllocationController : ControllerBase
        {
            private readonly IMediator _mediator;
            public VehicleAllocationController(IMediator mediator) => _mediator = mediator;

            [HttpPost, Route("GetAllVehiclesRepairs")]
            public async Task<IActionResult> GetAllVehiclesRepairs([FromBody] GetVehiclesRepairRequest request)
            {
                var response = await _mediator.Send(new GetAllVehiclesRepairQuery(request.Pagination, request.Filter));
                return StatusCode(response.ResponseCode, response);
            }

            [Produces("application/json")]
            [SwaggerResponse(200, type: typeof(OMSResponse))]
            [SwaggerResponse(404, type: typeof(OMSResponse))]
            [HttpGet, Route("GetVehicleRepairById/{vehicleRepairId}")]
            public async Task<IActionResult> GetVehicleAllocationById(Guid vehicleRepairId)
            {
                var response = await _mediator.Send(new GetVehicleRepairByIdQuery(vehicleRepairId));
                return StatusCode(response.ResponseCode, response);
            }

            [Produces("application/json")]
            [SwaggerResponse(201, type: typeof(OMSResponse))]
            [SwaggerResponse(404, type: typeof(OMSResponse))]
            [SwaggerResponse(500, type: typeof(OMSResponse))]
            [HttpPost, Route("CreateVehicleRepair")]
            public async Task<IActionResult> CreateVehicleRepair(VehicleRepairDto VehicleRepairDto)
            {
                var response = await _mediator.Send(new CreateVehicleRepairCommand(VehicleRepairDto));
                return StatusCode(response.ResponseCode, response);
            }

            [Produces("application/json")]
            [SwaggerResponse(200, type: typeof(OMSResponse))]
            [SwaggerResponse(404, type: typeof(OMSResponse))]
            [SwaggerResponse(500, type: typeof(OMSResponse))]
            [HttpPatch, Route("UpdateVehicleRepair")]
            public async Task<IActionResult> UpdateVehicleRepair(VehicleRepairDto VehicleRepairDto)
            {
                var response = await _mediator.Send(new UpdateVehicleRepairCommand(VehicleRepairDto));
                return StatusCode(response.ResponseCode, response);
            }

            [HttpDelete, Route("SoftDeleteVehicleRepair/{vehicleRepairId}/modifiedById/{modifiedById}")]
            public async Task<IActionResult> SoftDeleteVehicleRepair(Guid vehicleRepairId, Guid modifiedById)
            {
                var response = await _mediator.Send(new SoftDeleteVehicleRepairCommand(vehicleRepairId, modifiedById));
                return StatusCode(response.ResponseCode, response);
            }
        }
    }
}
