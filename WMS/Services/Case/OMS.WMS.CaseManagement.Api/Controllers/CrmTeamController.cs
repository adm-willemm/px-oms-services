using Microsoft.AspNetCore.Mvc;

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

        [HttpGet("GetCrmTeamByRegionId")]  
        public async Task<IActionResult> GetCrmTeamByRegionId(Guid RegionId)
        {
            var data = await _crmTeamService.GetCrmTeamByRegionIdAsync(RegionId);
            return await ResponseHandler.Success(data);
        }

        [HttpGet("GetAllCrmTeam")] 
        public async Task<IActionResult> GetAllCrmTeam()
        {
            var data = await _crmTeamService.GetAllCrmTeamAsync(); 
            return await ResponseHandler.Success(data);
        }
        
        [HttpGet("GetAllCrmTeamMembersByTeamId")]  
        public async Task<IActionResult> GetAllCrmTeamMembersByTeamId(Guid TeamId)
        {
            var data = await _crmTeamService.GetAllCrmTeamMembersByTeamIdAsync(TeamId); 
            return await ResponseHandler.Success(data);
        }
    }
}
