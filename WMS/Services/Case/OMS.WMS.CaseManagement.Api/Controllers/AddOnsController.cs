using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Service.Models.Responses;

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
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmServiceTypesOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCrmServiceTypes()
        {
            var data = await _crmAddOnsService.GetAllServiceTypesAsync();
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllCrmRequestTypes")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmRequestTypesOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCrmRequestTypes(int? ServiceTypeId = 0)
        {
            var data = await _crmAddOnsService.GetAllRequestTypesAsync(ServiceTypeId);
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllCaseCategories")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCaseCategoriesOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCaseCategories(int? RequestTypeId = 0)
        {
            var data = await _crmAddOnsService.GetAllCaseCategoriesAsync(RequestTypeId);
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllCaseStatuses")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmCaseStatusesOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCaseStatuses()
        {
            var data = await _crmAddOnsService.GetAllCaseStatusesAsync();
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllServiceCaseTypes")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)] 
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmServiceCaseTypesOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllServiceCaseTypes()
        {
            var data = await _crmAddOnsService.GetAllServiceCaseTypesAsync(); 
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetAllServiceCaseItems")] 
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmServiceCaseItemsOutputModel), StatusCodes.Status200OK)] 
        public async Task<IActionResult> GetAllServiceCaseItems(int? CaseCategoryId = 0)
        {
            var data = await _crmAddOnsService.GetAllServiceCaseItemsAsync(CaseCategoryId);
            return StatusCode(data.ResponseCode, data);
        }
    }
}
