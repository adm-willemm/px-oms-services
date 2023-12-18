using Azure;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Request;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Data.Requests;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.StockTicket.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StockTicketController : ControllerBase
{
    private readonly Services.StockTicketService.IStockTicketService repository;

    public StockTicketController(
                        Services.StockTicketService.IStockTicketService stktsvc)
    {
        this.repository = stktsvc;
    }

    [HttpPost, Route("GetAllStockTickets")]
    public async Task<IActionResult> GetStockTickets([FromBody] GetStockTicketsRequest request, CancellationToken token = default)
    {

        var response = await this.repository.GetAllStockTickets(request.Pagination, request.Filter, token);

        var data = response.EntityData?.Adapt<List<BuildingBlocks.Domain.Models.StockTicketDto>>();

        var result = OMSResponse.CustomExistsResponse(
                    new
                    {
                        Data = data,
                        CurrentPage = request.Pagination.Page,
                        PageSize = request.Pagination.PageSize,
                        OrderBy = request.Pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(response.TotalCount / (double)request.Pagination.PageSize)
                    });

        return StatusCode(result.ResponseCode, result);
    }

    [HttpGet, Route("GetStockTicketById/{id}")]
    [ProducesResponseType(typeof(StockTicketDto), StatusCodes.Status200OK)]
 

    public async Task<IActionResult> GetStockTicketById(Guid id, CancellationToken token = default)
    {
        try
        {
            var data = await this.repository.GetAsync(id, token);
            return await ResponseHandler.Success(data?.Adapt<StockTicketDto>());
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }

    [HttpGet, Route("GetStockTicketByJobCardId/{id}")]
    [ProducesResponseType(typeof(StockTicketDto), StatusCodes.Status200OK)]

    public async Task<IActionResult> GetStockTicketByJobCardId(Guid id, CancellationToken token = default)
    {
        try
        {
            var data = await this.repository.GetStockTicketByJobCardId(id, token);
            return await ResponseHandler.Success(data?.Adapt<StockTicketDto>());
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }

    [HttpPost, Route("CreateStockTicket")]
    [ProducesResponseType(typeof(StockTicketDto), StatusCodes.Status201Created)]

    public async Task<IActionResult> CreateStockTicket([FromBody] StockTicketDto model, CancellationToken token = default)
    {
        try
        {
            var newId = await this.repository.InsertAsync(model.Adapt<BuildingBlocks.Domain.Entities.StockTicket>(), token);
            if (!newId.Equals(Guid.Empty))
            {
                var data = await this.repository.GetAsync(newId);
                return await ResponseHandler.Success(data?.Adapt<StockTicketDto>());
            }

            return await ResponseHandler.UnprocessableEntity(new Exception("The system was unable to process this entity!"));
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }

    [HttpPut, Route("UpdateStockTicket")]
    [ProducesResponseType(typeof(StockTicketDto), StatusCodes.Status202Accepted)]
    public async Task<IActionResult> UpdateStockTicket(Guid id, [FromBody] StockTicketDto model)
    {
        try
        {
            //await new Data.Validators.StockTicketValidator().ValidateAndThrowAsync(model);
            if (await this.repository.UpdateAsync(model.Adapt<BuildingBlocks.Domain.Entities.StockTicket>()))
            {
                var data = await this.repository.GetAsync(model.Id);
                return await ResponseHandler.Success(data?.Adapt<StockTicketDto>());
            }

            return await ResponseHandler.BadRequest();
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }

    [HttpDelete, Route("DeleteStockTicketById/{id}")]
    [ProducesResponseType(typeof(StockTicketDto), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(StockTicketDto), StatusCodes.Status202Accepted)]
    public async Task<IActionResult> DeleteStockTicketById(Guid id)
    {
        try
        {
            if (await this.repository.DeleteAsync(id))
            {
                return await ResponseHandler.Accepted(string.Empty, id);
            }

            return await ResponseHandler.NoContent();
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }

    [HttpGet, Route("GetStockTicketTypes")]
    [ProducesResponseType(typeof(StockTicketDto), StatusCodes.Status200OK)]

    public async Task<IActionResult> GetStockTicketTypes(CancellationToken token = default)
    {
        try
        {
            var data = await this.repository.GetAllStockTicketTypesAsync(token);
            return await ResponseHandler.Success(data?.Adapt<List<StockTicketTypeDto>>());
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }

    [HttpGet, Route("GetStockTicketStatusses")]
    public async Task<IActionResult> GetStockTicketStatusses()
    {
        try
        {
            var data = await this.repository.GetAllStockTicketStatusesAsync();
            return await ResponseHandler.Success(data); ;
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }


}
