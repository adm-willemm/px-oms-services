using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OMS.WMS.Warehouse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseController : ControllerBase
    {
        //[HttpPost("SubmitStockTicket")]
        //public async Task<IActionResult> SubmitStockTicket([FromBody] StockTicket model)
        //{
        //    try
        //    {
        //        //  nb! stock-ticket is beign submitted into the wms
        //        //  1.  submit to workflow process

        //        return await ResponseHandler.Success<bool>(true);
        //        //return await ResponseHandler.NoContent();
        //    }
        //    catch (Exception ex)
        //    {
        //        return await ResponseHandler.Error(ex);
        //    }
        //}

        //// GET: api/<WarehouseController>
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        //// GET api/<WarehouseController>/5
        //[HttpGet("{id}")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        //// POST api/<WarehouseController>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        //// PUT api/<WarehouseController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/<WarehouseController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
