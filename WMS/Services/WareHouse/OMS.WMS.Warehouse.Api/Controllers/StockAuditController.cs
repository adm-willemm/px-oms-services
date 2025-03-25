using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Warehouse.Data.Models.Requests;
using OMS.WMS.Warehouse.Domain.Models.Requests;
using OMS.WMS.WareHouse.Service.Commands.StockAudits;
using OMS.WMS.WareHouse.Service.Commands.Warehouses;
using OMS.WMS.WareHouse.Service.Query.StockAudits;
using OMS.WMS.WareHouse.Service.Query.Warehouses;
using Swashbuckle.AspNetCore.Annotations;

namespace OMS.WMS.Warehouse.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StockAuditController : ControllerBase
{
    private readonly IMediator _mediator;
    public StockAuditController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost, Route("GetAllStockAudits")]
    public async Task<IActionResult> GetAllStockAudits([FromBody] GetStockTicketsRequest request)
    {
        var response = await _mediator.Send(new GetAllStockAuditsQuery(request.Pagination, request.Filter));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [HttpGet, Route("GetStockAuditById/{stockAuditId}")]
    public async Task<IActionResult> GetStockAuditById(Guid stockAuditId)
    {
        var response = await _mediator.Send(new GetStockAuditByIdQuery(stockAuditId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [HttpGet, Route("GetStockAuditItemById/{stockAuditItemId}")]
    public async Task<IActionResult> GetStockAuditItemById(Guid stockAuditItemId)
    {
        var response = await _mediator.Send(new GetStockAuditItemByIdQuery(stockAuditItemId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [HttpGet, Route("GetStockAuditItemsByStockAuditId/{stockAuditId}")]
    public async Task<IActionResult> GetStockAuditItemsByStockAuditId(Guid stockAuditId)
    {
        var response = await _mediator.Send(new GetStockAuditItemsByStockAuditIdQuery(stockAuditId));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(201, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpPost, Route("CreateStockAudit")]
    public async Task<IActionResult> CreateStockAudit(StockAuditDto stockAuditDto)
    {
        var response = await _mediator.Send(new CreateStockAuditCommand(stockAuditDto));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(201, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpPost, Route("CreateStockAuditItem")]
    public async Task<IActionResult> CreateStockAuditItem(StockAuditItemDto stockAuditItemDto)
    {
        var response = await _mediator.Send(new CreateStockAuditItemCommand(stockAuditItemDto));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpPatch, Route("UpdateStockAudit")]
    public async Task<IActionResult> UpdateStockAudit(StockAuditDto stockAuditDto)
    {
        var response = await _mediator.Send(new UpdateStockAuditCommand(stockAuditDto));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [SwaggerResponse(200, type: typeof(OMSResponse))]
    [SwaggerResponse(404, type: typeof(OMSResponse))]
    [SwaggerResponse(500, type: typeof(OMSResponse))]
    [HttpPatch, Route("UpdateStockAuditItem")]
    public async Task<IActionResult> UpdateStockAuditItem(StockAuditItemDto stockAuditItemDto)
    {
        var response = await _mediator.Send(new UpdateStockAuditItemCommand(stockAuditItemDto));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpPost, Route("CompleteStockAudit")]
    public async Task<IActionResult> CompleteStockAudit([FromBody] CompleteStockAuditRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new CompleteStockAuditCommand(request), token);
        return StatusCode(response.ResponseCode, response);
    }

    [HttpDelete, Route("DeleteStockAuditItem/{Id}")]
    public async Task<IActionResult> DeleteStockTicketItem(Guid Id)
    {
        var response = await _mediator.Send(new DeleteStockAuditItemCommand(Id));
        return StatusCode(response.ResponseCode, response);
    }
}