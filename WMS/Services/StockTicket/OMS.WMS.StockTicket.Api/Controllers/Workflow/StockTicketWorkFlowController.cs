using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.AttributesManager;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Services.StockTicketService;
using OMS.WMS.StockTicket.Api.Validators;

namespace OMS.WMS.StockTicket.Api.Controllers.Workflow
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockTicketWorkFlowController : ControllerBase
    {
        private readonly AutoMapper.IMapper autoMapper;
        private readonly IWorkflowService repository;

        public StockTicketWorkFlowController(
             AutoMapper.IMapper mpr,
                        IWorkflowService iwhsvc)
        {
            autoMapper = mpr;
            repository = iwhsvc;
        }


        [HttpGet]
        [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.Workflow), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(CancellationToken token = default)
        {
            try
            {
                var data = await repository.GetAllAsync(token);

                return await ResponseHandler.Success(data.Adapt<List<BuildingBlocks.Domain.Entities.Workflow>>());
            }
            catch (Exception ex)
            {
                return await ResponseHandler.BadRequest(ex);
            }
        }


        [HttpGet("{id}")]
        [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.Workflow), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(Guid id = default, CancellationToken token = default)
        {
            try
            {
                var data = await repository.GetAsync(id, token);

                return await ResponseHandler.Success(autoMapper.Map<BuildingBlocks.Domain.Entities.StockTicket> (data));

            }
            catch (Exception ex)
            {
                return await ResponseHandler.BadRequest(ex);
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.Workflow), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.Workflow), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.Workflow), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.Workflow), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.Workflow), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(BuildingBlocks.Domain.Entities.Workflow), StatusCodes.Status201Created)]
        public async Task<IActionResult> Post([FromBody] BuildingBlocks.Domain.Entities.StockTicket model, CancellationToken token = default)
        {
            try
            {
               // await new WorkflowValidator().ValidateAndThrowAsync(model);
                var newId = await repository.InsertAsync(model.Adapt<BuildingBlocks.Domain.Entities.Workflow>(), token);
                if (!newId.Equals(Guid.Empty))
                {
                    BuildingBlocks.Domain.Entities.Workflow? data = await repository.GetAsync(newId);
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
                await new WorkflowValidator().ValidateAndThrowAsync(model);
                if (await repository.UpdateAsync(model.Adapt<BuildingBlocks.Domain.Entities.Workflow>()))
                {
                    var data = await repository.GetAsync(model.Id);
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
                if (await repository.DeleteAsync(id))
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
