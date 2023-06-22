
using FluentValidation;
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
            return await Utilities.ResponseHandler.Success(autoMapper.Map<List<Models.StockTicketDto>>(data));
        }
        catch (Exception ex)
        {
            return await Utilities.ResponseHandler.BadRequest(ex);
        }
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken token = default)
    {
        try
        {
            var data = await this.repository.GetAsync(id, token);
            return await Utilities.ResponseHandler.Success(autoMapper.Map<Models.StockTicketDto>(data));
        }
        catch (Exception ex)
        {
            return await Utilities.ResponseHandler.BadRequest(ex);
        }
    }
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Models.StockTicketDto model, CancellationToken token = default)
    {
        try
        {
            var newId = await this.repository.InsertAsync(autoMapper.Map<Models.Entities.StockTicket>(model), token);
            if (!newId.Equals(Guid.Empty))
            {
                var data = await this.repository.GetAsync(newId);
                return await Utilities.ResponseHandler.Accepted($"/Get/{newId}", data);
            }

            return await Utilities.ResponseHandler.UnprocessableEntity(new Exception("The system was unable to process this entity!"));
        }
        catch (Exception ex)
        {
            return await Utilities.ResponseHandler.BadRequest(ex);
        }
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] Models.StockTicketDto model)
    {
        try
        {
            //await new Data.Validators.StockTicketValidator().ValidateAndThrowAsync(model);
            if (await this.repository.UpdateAsync(autoMapper.Map<Models.Entities.StockTicket>(model)))
            {
                var data = await this.repository.GetAsync(model.Id);
                return await Utilities.ResponseHandler.Accepted($"/Get/{model.Id}", data);
            }

            return await Utilities.ResponseHandler.BadRequest();
        }
        catch (Exception ex)
        {
            return await Utilities.ResponseHandler.BadRequest(ex);
        }
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            if (await this.repository.DeleteAsync(id))
            {
                return await Utilities.ResponseHandler.Accepted(string.Empty, id);
            }

            return await Utilities.ResponseHandler.NoContent();
        }
        catch (Exception ex)
        {
            return await Utilities.ResponseHandler.BadRequest(ex);
        }
    }
}
