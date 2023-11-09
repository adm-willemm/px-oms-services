using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OMS.WMS.Utilities.Api.Controllers.Barcode
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BarcodeScanController : ControllerBase
    {
        [HttpGet("FromCache{barcode}")]
        public async Task<IActionResult> FromCache(string barcode)
        {
            return new OkObjectResult(new
            {
                Success = true,
                Data = await Task.FromResult(
                                                new
                                                {
                                                    scan = barcode,
                                                    ContentTypes = "warehouse/bin-location/product/asset/document/stock-ticket",
                                                    found = new
                                                    {
                                                        type = "",
                                                        data = new { }
                                                    }
                                                })
            });
        }
        [HttpGet("Extended{barcode}")]
        public async Task<IActionResult> Extended(string barcode)
        {
            return await ResponseHandler.Success(true);
        }
        [HttpPost("Push{barcode}")]
        public async Task<IActionResult> Push([FromBody] object model)
        {
            return await ResponseHandler.Success(true);
        }
    }
}
