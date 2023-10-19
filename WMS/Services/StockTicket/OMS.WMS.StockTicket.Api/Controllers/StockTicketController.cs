using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(BuildingBlocks.Domain.Entities.StockTicket))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(BuildingBlocks.Domain.Entities.StockTicket))]
    [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.StockTicket), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken token = default)
    {
        try
        {
            var data = await this.repository.GetAllAsync(token);
            return await ResponseHandler.Success(data.Adapt<List<BuildingBlocks.Domain.Entities.StockTicket>>());
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }


    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(BuildingBlocks.Domain.Entities.StockTicket))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(BuildingBlocks.Domain.Entities.StockTicket))]
    [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.StockTicket), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(Guid id, CancellationToken token = default)
    {
        try
        {
            var data = await this.repository.GetAsync(id, token);
            return await ResponseHandler.Success(data?.Adapt<BuildingBlocks.Domain.Entities.StockTicket>());
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }


    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(BuildingBlocks.Domain.Entities.StockTicket))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(BuildingBlocks.Domain.Entities.StockTicket))]
    [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.StockTicket), StatusCodes.Status201Created)]
    public async Task<IActionResult> Post([FromBody] BuildingBlocks.Domain.Entities.StockTicket model, CancellationToken token = default)
    {
        try
        {
            var newId = await this.repository.InsertAsync(model.Adapt<BuildingBlocks.Domain.Entities.StockTicket>(), token);
            if (!newId.Equals(Guid.Empty))
            {
                var data = await this.repository.GetAsync(newId);
                return await ResponseHandler.Accepted($"/Get/{newId}", data);
            }

            return await ResponseHandler.UnprocessableEntity(new Exception("The system was unable to process this entity!"));
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }


    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status202Accepted, Type = typeof(BuildingBlocks.Domain.Entities.StockTicket))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(BuildingBlocks.Domain.Entities.StockTicket))]
    public async Task<IActionResult> Put(int id, [FromBody] StockTicketDto model)
    {
        try
        {
            //await new Data.Validators.StockTicketValidator().ValidateAndThrowAsync(model);
            if (await this.repository.UpdateAsync(model.Adapt<BuildingBlocks.Domain.Entities.StockTicket>()))
            {
                var data = await this.repository.GetAsync(model.Id);
                return await ResponseHandler.Accepted($"/Get/{model.Id}", data);
            }

            return await ResponseHandler.BadRequest();
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Delete(Guid id)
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
}
