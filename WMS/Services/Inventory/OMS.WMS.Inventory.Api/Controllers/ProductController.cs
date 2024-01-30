using BuildingBlocks.Infrastructure.AttributesManager;
using Microsoft.AspNetCore.Authorization;
using OMS.WMS.Inventory.Api.Filters;
using OMS.WMS.Inventory.Api.Request;
using OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;
using OMS.WMS.Inventory.Service.Models;
using OMS.WMS.Inventory.Service.Models.Input;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Api.Controllers
{
    //[Authorize]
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
        [ServiceFilter(typeof(ValidateProductExistsFilter))]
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

        /// <summary>
        /// Get Products by filters.
        /// </summary>
        /// <param name="request">The products filter request.</param>
        /// <returns>The paginated Products.</returns>
        [HttpPost("GetProductsByFilters")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(ProductOutputPaginatedData), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProductsByFilters([FromBody] GetProductsRequest request, CancellationToken token = default)
        {
            var data = await _mediator.Send(new GetProductsByFiltersQuery(request.Pagination, request.Filter), token);
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get a Product by its ID.
        /// </summary>
        /// <param name="Id">The ID of the Product.</param>
        /// <returns>The Product.</returns>
        [HttpGet("GetProductById/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(ProductOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProductById(Guid id)
        {
            var data = await _mediator.Send(new GetProductByIdQuery(id));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet, Route("ExportProducts")] 
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportProducts([FromQuery] ProductCsvExportInputModel request)
        {
            var response = await _mediator.Send(new GetProductsExportFilterQuery(request));
            return File(response.Content!, response.ContentType!, response.FileName); 
        }

        [HttpPost("GetChildProducts")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(ProductOutputPaginatedData), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetChildProducts([FromBody] GetProductsRequest request, Guid parentProductId)
        {
            var data = await _mediator.Send(new GetChildProductsQuery(request.Pagination, parentProductId));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpPost("CreateCompositeProduct")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ProductCategoryOutputModel), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateCompositeProduct(CreateCompositeProductRequest request)
        {
            var data = await _mediator.Send(new CreateCompositeProductCommand(request.ParentProductId, request.ChildProductId, request.IsParent));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetChildProductsByParentId/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(SpResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetChildProductsByParentId(Guid parentProductId)
        {
            var data = await _mediator.Send(new GetChildProductsByParentIdQuery(parentProductId));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetParentProductsByChildId/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(SpResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetParentProductsByChildId(Guid childProductId)
        {
            var data = await _mediator.Send(new GetParentProductsByChildIdQuery(childProductId));
            return StatusCode(data.ResponseCode, data);
        }
    }
}
