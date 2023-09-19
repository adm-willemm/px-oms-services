using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Service.Models.Responses;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AddOnsController : ControllerBase
    {
        private readonly ICrmAddOnsService _crmAddOnsService;

        public AddOnsController(ICrmAddOnsService crmAddOnsService)
        {
            _crmAddOnsService = crmAddOnsService;
        }

        [HttpGet("GetAllCaseArea")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCaseAreaOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCaseArea()
        {
            var data = await _crmAddOnsService.GetAllCaseAreaAsync();
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllCaseType")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCaseTypeOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCaseType()
        {
            var data = await _crmAddOnsService.GetAllCaseTypeAsync();
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllCaseSource")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCaseSourceOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCaseSource()
        {
            var data = await _crmAddOnsService.GetAllCaseSourceAsync();
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllCasePriority")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCasePriorityOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCasePriority()
        {
            var data = await _crmAddOnsService.GetAllCasePriorityAsync();
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllCaseProblemType")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCaseProblemTypeOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCaseProblemType()
        {
            var data = await _crmAddOnsService.GetAllCaseProblemTypeAsync();
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllCaseSolutionTypes")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCaseSolutionTypeOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCaseSolutionType()
        {
            var data = await _crmAddOnsService.GetAllCaseSolutionTypeAsync();
            return StatusCode(data.ResponseCode, data);
        }
    }
}
