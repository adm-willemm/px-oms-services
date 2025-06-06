using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.AttributesManager;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson.Serialization;
using OMS.WMS.Inventory.Api.Filters;
using OMS.WMS.Inventory.Api.Models;
using OMS.WMS.Inventory.Api.Request;
using OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;
using OMS.WMS.Inventory.Service.Models;
using OMS.WMS.Inventory.Service.Models.Input;
using OMS.WMS.Inventory.Service.Models.Output;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace OMS.WMS.Inventory.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;
        private ILogger<ProductController> logger;

        public ProductController(IMediator mediator, ILogger<ProductController> logger)
        {
            _mediator = mediator;
            this.logger = logger;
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
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateCompositeProduct([FromBody] CreateCompositeProductRequest request)
        {
            var data = await _mediator.Send(new CreateCompositeProductCommand(request.ParentProductId, request.ChildProductId, request.IsParent));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetChildProductsByParentId/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(SpResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetChildProductsByParentId(Guid id)
        {
            var data = await _mediator.Send(new GetChildProductsByParentIdQuery(id));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetParentProductsByChildId/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(SpResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetParentProductsByChildId(Guid id)
        {
            var data = await _mediator.Send(new GetParentProductsByChildIdQuery(id));
            return StatusCode(data.ResponseCode, data);
        }
        
        [HttpPut("OrderConsumables")]
        //[ApiKey]
        public async Task<IActionResult> OrderConsumables([FromBody] Service.Models.OrderRequest request)
        {
            logger.Log(LogLevel.Information, "Request Data: " + JsonSerializer.Serialize(request));
            var data = await _mediator.Send(new PlaceProductOrderCommand(request));
            logger.Log(LogLevel.Information, "Reponse Data: " + JsonSerializer.Serialize(data.ResponseData));
            return StatusCode(StatusCodes.Status200OK, data.ResponseData);
        }

        [HttpGet("GetProductList")]
        //[ApiKey]
        public async Task<IActionResult> GetProductList()
        {
            var data = await _mediator.Send(new GetProdutcListQuery());
            var result = data.Adapt<List<WinsProdListResponseModel>>();
            return StatusCode(StatusCodes.Status200OK, result);
        }
    }
}
