using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.AttributesManager;
using Microsoft.AspNetCore.Authorization;
using OMS.WMS.Inventory.Api.Filters;
using OMS.WMS.Inventory.Service.Infrastructure.Commands.UomCommands;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.UomQueries;
using OMS.WMS.Inventory.Service.Models.Input;
using OMS.WMS.Inventory.Service.Models.Output;
using OMS.WMS.Uom.Api.Request;

namespace OMS.WMS.Uom.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UomController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UomController(IMediator mediator)
        {
            _mediator = mediator;
        }

        //[HttpPost("CreateUom")]
        //[ServiceFilter(typeof(ValidationFilter))]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status409Conflict)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status201Created)] 
        //public async Task<IActionResult> CreateUom(CreateUomRequest request)
        //{
        //    var productInput = request.Adapt<UOMDto>();
        //    var data = await _mediator.Send(new CreateUomCommand(productInput));
        //    return StatusCode(data.ResponseCode, data);
        //}

        //[HttpPut("UpdateUom")]
        //[ServiceFilter(typeof(ValidationFilter))]
        //[ServiceFilter(typeof(ValidateUomExistsFilter))]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        //public async Task<IActionResult> UpdateUom(UpdateUomRequest request)
        //{
        //    var productInput = request.Adapt<UOMDto>();
        //    var data = await _mediator.Send(new UpdateUomCommand(productInput));
        //    return StatusCode(data.ResponseCode, data);
        //}

        /// <summary>
        /// Get Uoms by filters.
        /// </summary>
        /// <param name="request">The products filter request.</param>
        /// <returns>The paginated Uoms.</returns>
        [HttpGet("GetUomByFilters")] 
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(UomOutputPaginatedData), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUomsByFilters([FromQuery] UomFiltersInputModel request)
        {
            var data = await _mediator.Send(new GetUomByFiltersQuery(request));
            return StatusCode(data.ResponseCode, data); 
        }

        /// <summary>
        /// Get a Uom by its ID.
        /// </summary>
        /// <param name="Id">The ID of the Uom.</param>
        /// <returns>The Uom.</returns>
        [HttpGet("GetUomById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(UomOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUomById([FromQuery] int Id)
        {
            var data = await _mediator.Send(new GetUomByIdQuery(Id));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get a Uom by its Category ID.
        /// </summary>
        /// <param name="CategoryId">The Category ID of the Uom.</param>
        /// <returns>The Uom.</returns>
        [HttpGet("GetUomByCategoryId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(UomOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUomByCategoryId([FromQuery] int Id)
        {
            var data = await _mediator.Send(new GetUomsByCategoryIdQuery(Id));
            return StatusCode(data.ResponseCode, data); 
        }
    }
}
