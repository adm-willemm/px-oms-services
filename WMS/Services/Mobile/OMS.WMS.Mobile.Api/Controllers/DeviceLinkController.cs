
using System.Net;

using Microsoft.AspNetCore.Mvc;
using MediatR;
using MongoDB.Driver;
using OMS.WMS.Mobile.Domain.Models;
using OMS.WMS.Utilities.Service.Extensions;

namespace OMS.WMS.Mobile.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DeviceLinkController : ControllerBase
{
    #region ctor & declarations

    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    public DeviceLinkController(
                    IMediator mediator,
                    IConfiguration configuration)
    {
        _mediator = mediator;
        _configuration = configuration;
    }

    #endregion

    [HttpPost("InitiateLink/{pid}")]
    public async Task<IActionResult> InitiateLink(string pid, CancellationToken token = default)
    {
        var result = await _mediator.Send(new Domain.Models.InitDeviceLinkCommand(Guid.Parse(pid)), token);

        return await Task.FromResult(StatusCode((int)HttpStatusCode.OK, new InitDeviceLinkResponse { StatusCode = HttpStatusCode.OK, DeviceId = result }));
    }
    [HttpPost("CompleteLink")]
    public async Task<IActionResult> CompleteLink([FromBody] BuildingBlocks.Domain.Models.DeviceDto device)
    {
        /// todo:   validate fully populated device-dto, update to database & update device status to active!
        return await Task.FromResult(StatusCode((int)HttpStatusCode.BadRequest, new NotSupportedException()));
    }
}
