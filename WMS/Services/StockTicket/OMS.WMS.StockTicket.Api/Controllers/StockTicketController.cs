using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Services.StockTicketService;
using OMS.WMS.StockTicket.Api.Validators;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OMS.WMS.StockTicket.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockTicketController : ControllerBase
    {
        private readonly AutoMapper.IMapper autoMapper;
        private readonly IStockTicketService _stockTicketService;

        public StockTicketController(
        AutoMapper.IMapper mpr,
           IStockTicketService stockTicketService)
        {
            autoMapper = mpr;
            _stockTicketService = stockTicketService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.StockTicket), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken token = default)
        {
            try
            {
                var data = await _stockTicketService.GetAllAsync(token);

                return await ResponseHandler.Success(data.Adapt<List<BuildingBlocks.Domain.Entities.StockTicket>>());
            }
            catch (Exception ex)
            {
                return await ResponseHandler.BadRequest(ex);
            }
        }


        [HttpGet("{id}")]
        [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.StockTicket), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(Guid id = default, CancellationToken token = default)
        {
            try
            {
                var data = await _stockTicketService.GetAsync(id, token);

                return await ResponseHandler.Success(autoMapper.Map<BuildingBlocks.Domain.Entities.StockTicket>(data));

            }
            catch (Exception ex)
            {
                return await ResponseHandler.BadRequest(ex);
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.StockTicket), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.StockTicket), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.StockTicket), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.StockTicket), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.StockTicket), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.StockTicket), StatusCodes.Status201Created)]
        public async Task<IActionResult> Post([FromBody] BuildingBlocks.Domain.Entities.StockTicket model, CancellationToken token = default)
        {
            try
            {
                // await new WorkflowValidator().ValidateAndThrowAsync(model);
                var newId = await _stockTicketService.InsertAsync(model.Adapt<BuildingBlocks.Domain.Entities.StockTicket>(), token);
                if (!newId.Equals(Guid.Empty))
                {
                    var data = await _stockTicketService.GetAsync(newId);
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
        public async Task<IActionResult> Put(int id, [FromBody] WorkflowDto model)
        {
            try
            {

                if (await _stockTicketService.UpdateAsync(model.Adapt<BuildingBlocks.Domain.Entities.StockTicket>()))
                {
                    var data = await _stockTicketService.GetAsync(model.Id);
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
                if (await _stockTicketService.DeleteAsync(id))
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
}
 