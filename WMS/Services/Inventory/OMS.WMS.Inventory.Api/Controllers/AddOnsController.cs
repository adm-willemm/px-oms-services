using Microsoft.AspNetCore.Authorization;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.Addons;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AddOnsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AddOnsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        //[ServiceFilter(typeof(AuthenticationFilter))]
        [HttpGet("GetProductCategories")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProductCategoryOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProductCategories()
        {
            var data = await _mediator.Send(new GetProductCategoriesQuery());
            return StatusCode(data.ResponseCode, data);
        }

        //[ServiceFilter(typeof(AuthenticationFilter))]
        [HttpGet("GetProductClasses")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProductClassOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProductClasses()
        {
            var data = await _mediator.Send(new GetProductClassesQuery());
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetProductTypes")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProductTypeOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProductTypes()
        {
            var data = await _mediator.Send(new GetProductTypesQuery());
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetUOMCategories")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProductCategoryOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUOMCategories()
        { 
            var data = await _mediator.Send(new GetUOMCategoriesQuery());
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetInventoryStatus")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProductTypeOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInventoryStatus()
        {
            var data = await _mediator.Send(new GetInventoryStatusQuery());
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetProductStatus")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProductTypeOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProductStatus()
        {
            var data = await _mediator.Send(new GetProductStatusQuery());
            return StatusCode(data.ResponseCode, data);
        }
    }
}
