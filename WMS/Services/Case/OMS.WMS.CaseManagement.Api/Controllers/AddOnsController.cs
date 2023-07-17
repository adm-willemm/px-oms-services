using Microsoft.AspNetCore.Mvc;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddOnsController : ControllerBase
    {
        private readonly ICrmAddOnsService _crmAddOnsService;

        public AddOnsController(ICrmAddOnsService crmAddOnsService)
        {
            _crmAddOnsService = crmAddOnsService;
        }

        [HttpGet("GetAllCrmServiceTypes")]
        public async Task<IActionResult> GetAllCrmServiceTypes()
        {
            var data = await _crmAddOnsService.GetAllServiceTypesAsync();
            return await ResponseHandler.Success(data);
        }

        [HttpGet("GetAllCrmRequestTypes")]
        public async Task<IActionResult> GetAllCrmRequestTypes()
        {
            var data = await _crmAddOnsService.GetAllRequestTypesAsync();
            return await ResponseHandler.Success(data);
        }
    }
}
