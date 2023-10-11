using BuildingBlocks.Infrastructure.AttributesManager;
using Microsoft.AspNetCore.Authorization;
using OMS.WMS.Inventory.Api.Filters;
using OMS.WMS.Inventory.Api.Request;
using OMS.WMS.Inventory.Service.Infrastructure.Commands.InventoryCommands;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.InventoryQueries;
using OMS.WMS.Inventory.Service.Models.Input;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public InventoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("CreateInventory")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status201Created)] 
        public async Task<IActionResult> CreateInventory(CreateInventoryRequest request)
        {
            var productInput = request.Adapt<CreateInventoryInputModel>();
            var data = await _mediator.Send(new CreateInventoryCommand(productInput));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpPut("UpdateInventory")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ServiceFilter(typeof(ValidateInventoryExistsFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateInventory(UpdateInventoryRequest request)
        {
            var productInput = request.Adapt<UpdateInventoryInputModel>();
            var data = await _mediator.Send(new UpdateInventoryCommand(productInput));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpDelete("DeleteInventory")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ServiceFilter(typeof(ValidateInventoryExistsFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteInventory(DeleteInventoryRequest request)
        {
            var productInput = request.Adapt<DeleteInventoryInputModel>();
            var data = await _mediator.Send(new DeleteInventoryCommand(productInput));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpPut("SetInventoryStatus")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ServiceFilter(typeof(ValidateInventoryExistsFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SetInventoryStatus(InventoryStatusRequest request)
        {
            var productInput = request.Adapt<InventoryStatusInputModel>();
            var data = await _mediator.Send(new UpdateInventoryStatusCommand(productInput));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get Inventorys by filters.
        /// </summary>
        /// <param name="request">The products filter request.</param>
        /// <returns>The paginated Inventorys.</returns>
        [HttpGet("GetInventoryByFilters")] 
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(InventoryOutputPaginatedData), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInventorysByFilters([FromQuery] InventoryFiltersInputModel request)
        {
            var data = await _mediator.Send(new GetInventoryByFiltersQuery(request));
            return StatusCode(data.ResponseCode, data); 
        }

        /// <summary>
        /// Get a Inventory by its ID.
        /// </summary>
        /// <param name="Id">The ID of the Inventory.</param>
        /// <returns>The Inventory.</returns>
        [HttpGet("GetInventoryById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(InventoryOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInventoryById([FromQuery] Guid Id)
        {
            var data = await _mediator.Send(new GetInventoryByIdQuery(Id));
            return StatusCode(data.ResponseCode, data);
        }


        /// <summary>
        /// Get a Inventory by its By WarehouseID.
        /// </summary>
        /// <param name="Id">The ID of the Inventory.</param>
        /// <returns>The Inventory.</returns>
        [HttpGet("GetInventoriesByWarehouseId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(InventoryOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInventoriesByWarehouseId([FromQuery] Guid Id)
        {
            OMSResponse data = await _mediator.Send(new GetInventoriesByWarehouseIdQuery(Id));

            return StatusCode(data.ResponseCode, data);
        }
    }
}
