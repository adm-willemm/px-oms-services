using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Warehouse.Api.Validators;
using OMS.WMS.WareHouse.Service.Contract;

namespace OMS.WMS.Warehouse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CRUDController : ControllerBase
    {
        private readonly IWarehouseService repository;

        public CRUDController(
                        IWarehouseService iwhsvc)
        {
            this.repository = iwhsvc;
        }
        
        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken token = default)
        {
            try
            {
                var data = new object();
                return await ResponseHandler.Success(data.Adapt<List<WarehouseDto>>());
            }
            catch (Exception ex)
            {
                return await ResponseHandler.BadRequest(ex);
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id = default, CancellationToken token = default)
        {
            try
            {
                var data = new object();
                return await ResponseHandler.Success(data?.Adapt<WarehouseDto>());
            }
            catch (Exception ex)
            {
                return await ResponseHandler.BadRequest(ex);
            }
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] WarehouseDto model, CancellationToken token = default)
        {
            try
            {
                await new WarehouseValidator().ValidateAndThrowAsync(model);
                var newId = new object();
                if (!newId.Equals(Guid.Empty))
                {
                    var data = new object();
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
        public async Task<IActionResult> Put(int id, [FromBody] WarehouseDto model)
        {
            try
            {
                await new WarehouseValidator().ValidateAndThrowAsync(model);
                //if (await this.repository.up(model.Adapt<BuildingBlocks.Domain.Entities.WareHouse>()))
                //{
                //    var data = new object();
                //    return await ResponseHandler.Accepted($"/Get/{model.Id}", data);
                //}
                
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
                //if (await this.repository.DeleteAsync(id))
                //{
                //    return await ResponseHandler.Accepted(string.Empty, id);
                //}

                return await ResponseHandler.NoContent();
            }
            catch (Exception ex)
            {
                return await ResponseHandler.BadRequest(ex);
            }
        }
    }
}
