using BuildingBlocks.Infrastructure.AttributesManager;
using Microsoft.AspNetCore.Authorization;
using OMS.WMS.Inventory.Api.Filters;
using OMS.WMS.Inventory.Api.Request;
using OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;
using OMS.WMS.Inventory.Service.Models.Input;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductController(IMediator mediator)
        {
            _mediator = mediator;
        } 

        [HttpPost("CreateProduct")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ProductCategoryOutputModel), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateProduct(CreateProductRequest request) 
        {
            var productInput = request.Adapt<CreateProductInputModel>();
            var data = await _mediator.Send(new CreateProductCommand(productInput));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpPut("UpdateProduct")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ServiceFilter(typeof(ValidateProductExistsFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateProduct(UpdateProductRequest request)
        {
            var productInput = request.Adapt<UpdateProductInputModel>();
            var data = await _mediator.Send(new UpdateProductCommand(productInput));
            return StatusCode(data.ResponseCode, data);
        }
        
        [HttpDelete("DeleteProduct")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteProduct(DeleteProductRequest request) 
        {
            var productInput = request.Adapt<DeleteProductInputModel>();
            var data = await _mediator.Send(new DeleteProductCommand(productInput));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpPut("SetProductStatus")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ServiceFilter(typeof(ValidateProductExistsFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SetProductStatus(ProductStatusRequest request)
        { 
            var productInput = request.Adapt<ProductStatusInputModel>(); 
            var data = await _mediator.Send(new UpdateProductStatusCommand(productInput));
            return StatusCode(data.ResponseCode, data);
        }
    }
}
