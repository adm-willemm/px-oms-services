using BuildingBlocks.Domain.Models.Request.StockTicketRequests;
using BuildingBlocks.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Services.StockTicketService;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OMS.WMS.StockTicket.Api.Controllers.Workflow
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockTicketProcessingController : ControllerBase
    {
        private readonly AutoMapper.IMapper autoMapper;
        private readonly IWorkflowService repository;

        public StockTicketProcessingController(
                        AutoMapper.IMapper mpr,
                        IWorkflowService iwhsvc)
        {
            autoMapper = mpr;
            repository = iwhsvc;
        }

        [HttpPost("SubmitStockTicket")]
        public async Task<IActionResult> SubmitStockTicket([FromQuery] string action, [FromBody] StockTicketDto model)
        {
            try
            {
                return await ResponseHandler.Success(true);
            }
            catch (Exception ex)
            {
                return await ResponseHandler.Error(ex);
            }
        }

        //// GET: api/<WorkflowController>
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        //// GET api/<WorkflowController>/5
        //[HttpGet("{id}")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        //// POST api/<WorkflowController>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        //// PUT api/<WorkflowController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/<WorkflowController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
