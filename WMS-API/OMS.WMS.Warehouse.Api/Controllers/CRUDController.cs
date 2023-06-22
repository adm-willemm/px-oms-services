using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Linq;

using Microsoft.AspNetCore.Mvc;

using FluentValidation;

namespace OMS.WMS.Warehouse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CRUDController : ControllerBase
    {
        private readonly AutoMapper.IMapper autoMapper;
        private readonly Services.Warehouse.IWarehouseService repository;

        public CRUDController(
                        AutoMapper.IMapper mpr,
                        Services.Warehouse.IWarehouseService iwhsvc)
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
                return await Utilities.ResponseHandler.Success(autoMapper.Map<List<Models.WarehouseDto>>(data));
            }
            catch (Exception ex)
            {
                return await Utilities.ResponseHandler.BadRequest(ex);
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id = default, CancellationToken token = default)
        {
            try
            {
                var data = await this.repository.GetAsync(id, token);
                return await Utilities.ResponseHandler.Success(autoMapper.Map<Models.WarehouseDto>(data));
            }
            catch (Exception ex)
            {
                return await Utilities.ResponseHandler.BadRequest(ex);
            }
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Models.WarehouseDto model, CancellationToken token = default)
        {
            try
            {
                await new Data.Validators.WarehouseValidator().ValidateAndThrowAsync(model);
                var newId = await this.repository.InsertAsync(autoMapper.Map<Models.Entities.Warehouse>(model), token);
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
        public async Task<IActionResult> Put(int id, [FromBody] Models.WarehouseDto model)
        {
            try
            {
                await new Data.Validators.WarehouseValidator().ValidateAndThrowAsync(model);
                if (await this.repository.UpdateAsync(autoMapper.Map<Models.Entities.Warehouse>(model)))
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
}
