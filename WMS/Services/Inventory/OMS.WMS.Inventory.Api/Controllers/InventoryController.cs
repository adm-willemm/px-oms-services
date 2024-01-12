using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.AttributesManager;
using Microsoft.AspNetCore.Authorization;
using OMS.WMS.Inventory.Api.Filters;
using OMS.WMS.Inventory.Api.Request;
using OMS.WMS.Inventory.Service.Infrastructure.Commands.InventoryCommands;
using OMS.WMS.Inventory.Service.Infrastructure.Queries;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.InventoryQueries;
using OMS.WMS.Inventory.Service.Models;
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
        //[ServiceFilter(typeof(ValidationFilter))]
        public async Task<IActionResult> CreateInventory(CreateInventoryRequest request)
        {
            var productInput = request.Adapt<CreateInventoryInputModel>();
            var data = await _mediator.Send(new CreateInventoryCommand(productInput));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpPut("UpdateInventory")]
        //[ServiceFilter(typeof(ValidationFilter))]
        //[ServiceFilter(typeof(ValidateInventoryExistsFilter))]
        public async Task<IActionResult> UpdateInventory(UpdateInventoryRequest request)
        {
            var productInput = request.Adapt<UpdateInventoryInputModel>();
            var data = await _mediator.Send(new UpdateInventoryCommand(productInput));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpDelete("DeleteInventory")]
        //[ServiceFilter(typeof(ValidationFilter))]
        //[ServiceFilter(typeof(ValidateInventoryExistsFilter))]
        public async Task<IActionResult> DeleteInventory(DeleteInventoryRequest request)
        {
            var productInput = request.Adapt<DeleteInventoryInputModel>();
            var data = await _mediator.Send(new DeleteInventoryCommand(productInput));
            return StatusCode(data.ResponseCode, data);
        }

        ///// <summary>
        ///// Get Inventorys by filters.
        ///// </summary>
        ///// <param name="request">The products filter request.</param>
        ///// <returns>The paginated Inventorys.</returns>
        //[HttpGet("GetInventoryByFilters")] 
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        //[ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        //[ProducesResponseType(typeof(InventoryOutputPaginatedData), StatusCodes.Status200OK)]
        //public async Task<IActionResult> GetInventorysByFilters([FromQuery] InventoryFiltersInputModel request)
        //{
        //    var data = await _mediator.Send(new GetInventoryByFiltersQuery(request));
        //    return StatusCode(data.ResponseCode, data); 
        //}

        [HttpPost("GetInventory")]
        public async Task<IActionResult> GetInventory([FromBody] GetInventoryRequest request)
        {
            OMSResponse data = await _mediator.Send(new GetInventoryByFiltersQuery(request.Pagination, request.Filter));
            return Ok(data);
        }        

        /// <summary>
        /// Get a Inventory by its ID.
        /// </summary>
        /// <param name="Id">The ID of the Inventory.</param>
        /// <returns>The Inventory.</returns>
        [HttpGet("GetInventoryById")]
        public async Task<IActionResult> GetInventoryById([FromQuery] Guid Id)
        {
            var data = await _mediator.Send(new GetInventoryByIdQuery(Id));
            return StatusCode(data.ResponseCode, data);
        }

        ///// <summary>
        ///// Get a Inventory by its By WarehouseID.
        ///// </summary>
        ///// <param name="Id">The ID of the Inventory.</param>
        ///// <returns>The Inventory.</returns>
        //[HttpGet("GetInventoriesByWarehouseId")]
        //public async Task<IActionResult> GetInventoriesByWarehouseId([FromQuery] Guid Id)
        //{
        //    OMSResponse data = await _mediator.Send(new GetInventoriesByWarehouseIdQuery(Id));

        //    return StatusCode(data.ResponseCode, data);
        //}
    }
}
