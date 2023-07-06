using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Api.Interface;
using OMS.WMS.CaseManagement.Api.Requests.FilterRequests;
using OMS.WMS.CaseManagement.Api.Responses;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CaseController : ControllerBase
    {
        private readonly ICaseManagementService _caseManagementService;

        public CaseController(ICaseManagementService caseManagementService) 
        {
            _caseManagementService = caseManagementService;
        }
        
        [HttpGet("GetCRMCasesByFilters")]
        public async Task<IActionResult> GetCRMCasesByFilters([FromQuery] CaseFilterRequest request) 
        {
            try 
            {
                var data = await _caseManagementService.GetCasesByFilterAsync(request);

                return StatusCode(data.StatusCode, data);
            }
            catch (Exception ex)
            {
                return StatusCode(ApiStatusConstants.InternalServerError, ex);
            }
        }

        [HttpGet("GetCRMCaseById")]
        public async Task<IActionResult> GetCRMCaseById([FromQuery] string Id)
        {
            try
            {
                var data = await _caseManagementService.GetCaseByIdAsync(Id);

                var response = data?.Adapt<CrmCaseOutputModel>();

                return await ResponseHandler.Success(response);
            }
            catch (Exception ex)
            {
                return await ResponseHandler.BadRequest(ex);
            }
        }
    }
}
