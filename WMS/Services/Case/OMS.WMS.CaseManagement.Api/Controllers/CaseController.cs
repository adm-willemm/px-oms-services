using BuildingBlocks.Infrastructure.ExtensionsManager;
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

        /// <summary>
        /// Get CRM cases by filters.
        /// </summary>
        /// <param name="request">The case filter request.</param>
        /// <returns>The paginated CRM cases.</returns>
        [HttpGet("GetCRMCasesByFilters")]
        [ProducesResponseType(typeof(CrmCaseOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCRMCasesByFilters([FromQuery] CaseFilterRequest request)
        {
            var data = await _caseManagementService.GetCasesByFilterAsync(request);
            Response.AddPaginationHeader(data.CurrentPage, data.PageSize, data.TotalCount, data.TotalPages);
            return Ok(data);
        }

        /// <summary>
        /// Get a CRM case by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM case.</param>
        /// <returns>The CRM case.</returns>
        [HttpGet("GetCRMCaseById")]
        [ProducesResponseType(typeof(CrmCaseOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCRMCaseById([FromQuery] string Id)
        {
            var data = await _caseManagementService.GetCaseByIdAsync(Id);
            return Ok(data);
        }

    }
}
