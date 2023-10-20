using BuildingBlocks.Domain.Models;
using OMS.WMS.UserProfile.Api.Request;
using OMS.WMS.UserProfile.Service.Infrastructure.Commands.DeviceUserCommands;

namespace OMS.WMS.UserProfile.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DeviceUserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DeviceUserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates case details.
        /// </summary>
        /// <param name="request">The request body containing device user.</param>
        /// <returns>The result of device user addition.</returns> 
        [HttpPost("CreateDeviceUser")]
        //[ServiceFilter(typeof(ValidationFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateDeviceUser(CreateDeviceUserRequest request)
        {
            var deviceUserInput = request.Adapt<DeviceUserDto>();
            var data = await _mediator.Send(new CreateDeviceUserCommand(deviceUserInput)); 
            return StatusCode(data.ResponseCode, data);
        }
    }
}
