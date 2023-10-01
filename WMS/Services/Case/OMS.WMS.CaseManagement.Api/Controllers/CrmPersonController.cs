using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Service.Models.Input;
using OMS.WMS.CaseManagement.Service.Models.Output;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CrmPersonController : ControllerBase
    {
        private readonly ICrmPersonService _crmPersonService;

        public CrmPersonController(ICrmPersonService crmPersonService)
        {
            _crmPersonService = crmPersonService;
        }

        [HttpGet("GetAllCrmPersonsByFilter")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmPersonsOutputPaginatedData), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCrmPersonsByFilter([FromQuery] GetCrmPersonsByFiltersInputModel model)
        {
            var data = await _crmPersonService.GetAllCrmPersonsByFilterAsync(model);
            return StatusCode(data.ResponseCode, data);
        }
    }
}
