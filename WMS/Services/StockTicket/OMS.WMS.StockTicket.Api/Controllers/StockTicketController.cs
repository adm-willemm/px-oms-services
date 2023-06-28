using BuildingBlocks.Domain.Models.Request.StockTicketRequests;
using BuildingBlocks.Infrastructure;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace OMS.WMS.StockTicket.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StockTicketController : ControllerBase
{
    private readonly AutoMapper.IMapper autoMapper;
    private readonly Services.StockTicketService.IStockTicketService repository;

    public StockTicketController(
                        AutoMapper.IMapper mpr,
                        Services.StockTicketService.IStockTicketService stktsvc)
    {
        this.autoMapper = mpr;
        this.repository = stktsvc;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken token = default)
    {
        try
        {
            var data = await this.repository.GetAllAsync(token);
            return await ResponseHandler.Success(data.Adapt<List<StockTicketDto>>());
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken token = default)
    {
        try
        {
            var data = await this.repository.GetAsync(id, token);
            return await ResponseHandler.Success(data.Adapt<StockTicketDto>());
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] StockTicketDto model, CancellationToken token = default)
    {
        try
        {
            var newId = await this.repository.InsertAsync(model.Adapt<BuildingBlocks.Domain.Entities.StockTicketEntities.StockTicket>(), token);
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
    public async Task<IActionResult> Put(int id, [FromBody] StockTicketDto model)
    {
        try
        {
            //await new Data.Validators.StockTicketValidator().ValidateAndThrowAsync(model);
            if (await this.repository.UpdateAsync(model.Adapt<BuildingBlocks.Domain.Entities.StockTicketEntities.StockTicket>()))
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
