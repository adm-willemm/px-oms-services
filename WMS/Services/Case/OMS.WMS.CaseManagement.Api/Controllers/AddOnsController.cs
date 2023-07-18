using BuildingBlocks.Domain.Models.Response;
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
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCrmServiceTypes()
        {
            var data = await _crmAddOnsService.GetAllServiceTypesAsync();
            return await ResponseHandler.Success(data);
        }

        [HttpGet("GetAllCrmRequestTypes")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCrmRequestTypes()
        {
            var data = await _crmAddOnsService.GetAllRequestTypesAsync();
            return await ResponseHandler.Success(data);
        }

        [HttpGet("GetAllCaseCategories")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCaseCategories()
        {
            var data = await _crmAddOnsService.GetAllCaseCategoriesAsync();
            return await ResponseHandler.Success(data);
        }

        [HttpGet("GetAllCaseStatuses")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCaseStatuses() 
        {
            var data = await _crmAddOnsService.GetAllCaseStatusesAsync();
            return await ResponseHandler.Success(data);
        }
    }
}
