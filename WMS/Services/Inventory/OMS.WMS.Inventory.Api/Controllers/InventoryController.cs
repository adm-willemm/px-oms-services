using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.AttributesManager;
using Microsoft.AspNetCore.Authorization;
using OMS.WMS.Inventory.Api.Filters;
using OMS.WMS.Inventory.Api.Request;
using OMS.WMS.Inventory.Service.Infrastructure.Commands.InventoryCommands;
using OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;
using OMS.WMS.Inventory.Service.Infrastructure.Queries;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.InventoryQueries;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;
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
        [HttpGet("GetInventoryById/{id}")]
        public async Task<IActionResult> GetInventoryById(Guid id)
        {
            var data = await _mediator.Send(new GetInventoryByIdQuery(id));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpPost("CreateCompositeInventory")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateCompositeInventory([FromBody] CreateCompositeInventoryRequest request)
        {
            var data = await _mediator.Send(new CreateCompositeInventoryCommand(request.ParentProductId, request.ChildProductId, request.IsParent));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetChildInventoriesByParentId/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(SpResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetChildInventoriesByParentId(Guid id)
        {
            var data = await _mediator.Send(new GetChildInventoriesByParentIdQuery(id));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetParentInventoriesByChildId/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(SpResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetParentInventoriesByChildId(Guid id)
        {
            var data = await _mediator.Send(new GetParentInventoriesByChildIdQuery(id));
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

        /// <summary>
        /// Get Total Of Assets By Warehouse Id.
        /// </summary>
        /// <param name="Id">The ID of the Warehouse.</param>
        /// <returns>The Total of the Assets.</returns>
        [HttpGet("GetTotalOfAssetsByWarehouseId/{id}")]
        public async Task<IActionResult> GetTotalOfAssetsByWarehouseId(Guid id)
        {
            var data = await _mediator.Send(new GetTotalOfAssetsByWarehouseIdQuery(id));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get Total Of Consumables By Warehouse Id.
        /// </summary>
        /// <param name="Id">The ID of the Warehouse.</param>
        /// <returns>The Total of the Consumables.</returns>
        [HttpGet("GetTotalOfConsumablesByWarehouseId/{id}")]
        public async Task<IActionResult> GetTotalOfConsumablesByWarehouseId(Guid id)
        {
            var data = await _mediator.Send(new GetTotalOfConsumablesByWarehouseIdQuery(id));
            return StatusCode(data.ResponseCode, data);
        }
    }
}
