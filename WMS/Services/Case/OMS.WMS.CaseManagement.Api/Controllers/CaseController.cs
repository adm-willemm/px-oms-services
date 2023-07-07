using BuildingBlocks.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Api.Interface;
using OMS.WMS.CaseManagement.Api.Requests.FilterRequests;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.CaseManagement.Api.Responses;
using Mapster;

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
            var data = await _caseManagementService.GetCasesByFilterAsync(request);
            Response.AddPaginationHeader(data.CurrentPage, data.PageSize, data.TotalCount, data.TotalPages);
            return Ok(data); 
        }

        [HttpGet("GetCRMCaseById")]
        public async Task<IActionResult> GetCRMCaseById([FromQuery] string Id)
        {
            var data = await _caseManagementService.GetCaseByIdAsync(Id);
            return StatusCode(data.StatusCode, data);
        }
    }
}
