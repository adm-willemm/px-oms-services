using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmTeam;
using OMS.WMS.CaseManagement.Service.Models.Input;
using OMS.WMS.CaseManagement.Service.Models.Output;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CrmTeamController : ControllerBase
    {
        private readonly ICrmTeamService _crmTeamService;
        private readonly IMediator _mediator;

        public CrmTeamController(ICrmTeamService crmTeamService, IMediator mediator)
        {
            _crmTeamService = crmTeamService;
            _mediator = mediator;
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


        /// <summary>
        /// Creates crm team.
        /// </summary>
        /// <param name="request">The request body containing crm team.</param>
        /// <returns>The result of crm team addition.</returns>
        [HttpPost("AddCrmTeam")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddCrmTeam([FromBody] CreateCrmTeamInputModel request)
        {
            var data = await _mediator.Send(new AddCrmTeamCommand(request));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Creates case details.
        /// </summary>
        /// <param name="request">The request body containing crm team.</param>
        /// <returns>The result of crm team update.</returns>
        [HttpPut("UpdateCrmTeam")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCrmTeam([FromBody] UpdateCrmTeamInputModel request)
        {
            var data = await _mediator.Send(new UpdateCrmTeamCommand(request));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get a CRM Team by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM Team.</param>
        /// <returns>The CRM Team.</returns>
        [HttpGet("GetCRMTeamById/{Id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        public async Task<IActionResult> GetCRMTeamById(Guid Id)
        {
            var data = await _mediator.Send(new GetCRMTeamByIdQuery(Id));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Assign User To Crm Team.
        /// </summary>
        /// <param name="request">The request body containing the team and person.</param>
        /// <returns>The result of Assign User To Crm Team creation.</returns>
        [HttpPost("AssignUserToCrmTeam")]
        public async Task<IActionResult> AssignUserToCrmTeam([FromBody] AssignUserToTeamInputModel request)
        {
            var data = await _mediator.Send(new AssignUserToCrmTeamCommand(request));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Remove User From Crm Team.
        /// </summary>
        /// <param name="request">The request body containing the team and person.</param>
        /// <returns>The result of Remove User From Crm Team creation.</returns>
        [HttpPost("RemoveUserFromCrmTeam")]
        public async Task<IActionResult> RemoveUserFromCrmTeam([FromBody] RemoveUserFromTeamInputModel request)
        {
            var data = await _mediator.Send(new RemoveUserFromCrmTeamCommand(request));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get a CRM Team Members by its Team ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM Team.</param>
        /// <returns>The CRM Team Members.</returns>
        [HttpGet("GetCRMTeamMembersByTeamId/{Id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        public async Task<IActionResult> GetCRMTeamMembersByTeamId(Guid Id)
        {
            var data = await _mediator.Send(new GetCRMTeamMembersByTeamIdQuery(Id));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet("GetCrmTeams")]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(CrmTeamOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCrmTeams()
        {
            var data = await _mediator.Send(new GetCrmTeamsQuery());
            return StatusCode(data.ResponseCode, data);
        }
    }
}
