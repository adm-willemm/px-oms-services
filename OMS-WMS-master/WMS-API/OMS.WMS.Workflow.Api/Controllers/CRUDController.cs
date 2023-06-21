
using Microsoft.AspNetCore.Mvc;

using FluentValidation;

namespace OMS.WMS.Workflow.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CRUDController : ControllerBase
    {
        private readonly AutoMapper.IMapper autoMapper;
        private readonly Services.Workflow.IWorkflowService repository;
        
        public CRUDController(
                        AutoMapper.IMapper mpr,
                        Services.Workflow.IWorkflowService iwhsvc)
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
                return await Utilities.ResponseHandler.Success(autoMapper.Map<List<Models.WorkflowDto>>(data));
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
                return await Utilities.ResponseHandler.Success(autoMapper.Map<Models.WorkflowDto>(data));
            }
            catch (Exception ex)
            {
                return await Utilities.ResponseHandler.BadRequest(ex);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Models.WorkflowDto model, CancellationToken token = default)
        {
            try
            {
                await new Data.Validators.WorkflowValidator().ValidateAndThrowAsync(model);
                var newId = await this.repository.InsertAsync(autoMapper.Map<Models.Entities.Workflow>(model), token);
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
        public async Task<IActionResult> Put(int id, [FromBody] Models.WorkflowDto model)
        {
            try
            {
                await new Data.Validators.WorkflowValidator().ValidateAndThrowAsync(model);
                if (await this.repository.UpdateAsync(autoMapper.Map<Models.Entities.Workflow>(model)))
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
