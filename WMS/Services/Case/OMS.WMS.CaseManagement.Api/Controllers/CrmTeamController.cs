using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Service.Models.Responses;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CrmTeamController : ControllerBase
    {
        private readonly ICrmTeamService _crmTeamService;

        public CrmTeamController(ICrmTeamService crmTeamService)
        {
            _crmTeamService = crmTeamService;
        }

        //[HttpGet("GetCrmTeamByRegionId")]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]

        //public async Task<IActionResult> GetCrmTeamByRegionId(Guid RegionId)
        //{
        //    var data = await _crmTeamService.GetCrmTeamByRegionIdAsync(RegionId);
        //    return await ResponseHandler.Success(data);
        //}

        [HttpGet("GetAllCrmTeam")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmTeamOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCrmTeam()
        {
            var data = await _crmTeamService.GetAllCrmTeamAsync();
            return StatusCode(data.ResponseCode, data);
        }

        //[HttpGet("GetAllCrmTeamMembersByTeamId")]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        //public async Task<IActionResult> GetAllCrmTeamMembersByTeamId(Guid TeamId)
        //{
        //    var data = await _crmTeamService.GetAllCrmTeamMembersByTeamIdAsync(TeamId);
        //    return await ResponseHandler.Success(data);
        //}

        [HttpGet("GetAllCrmUsersByCompanyId")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmUsersOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCrmUsersByCompanyId(Guid CompanyId)
        {
            var data = await _crmTeamService.GetAllCrmUsersByCompanyIdAsync(CompanyId);
            return StatusCode(data.ResponseCode, data);
        }
    }
}
