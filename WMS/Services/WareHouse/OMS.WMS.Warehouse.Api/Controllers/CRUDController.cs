using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Services.Warehouse;
using BuildingBlocks.Domain.Entities.WareHouseEntities;
using OMS.WMS.Warehouse.Api.Validators;
using FluentValidation;
using Mapster;

namespace OMS.WMS.Warehouse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CRUDController : ControllerBase
    {
        private readonly AutoMapper.IMapper autoMapper;
        private readonly IWarehouseService repository;

        public CRUDController(
                        AutoMapper.IMapper mpr,
                        IWarehouseService iwhsvc)
        {
            autoMapper = mpr;
            this.repository = iwhsvc;
        }
        
        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken token = default)
        {
            try
            {
                var data = await this.repository.GetAllAsync(token); 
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
                var data = await this.repository.GetAsync(id, token);
                return await ResponseHandler.Success(data.Adapt<WarehouseDto>());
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
                var newId = await this.repository.InsertAsync(model.Adapt<WareHouse>(), token);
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
        public async Task<IActionResult> Put(int id, [FromBody] WarehouseDto model)
        {
            try
            {
                await new WarehouseValidator().ValidateAndThrowAsync(model);
                if (await this.repository.UpdateAsync(model.Adapt<WareHouse>()))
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
}
