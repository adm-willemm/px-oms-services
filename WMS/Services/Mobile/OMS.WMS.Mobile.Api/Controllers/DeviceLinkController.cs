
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
        try
        {
            var result = await _mediator.Send(new Domain.Models.InitDeviceLinkCommand(Guid.Parse(pid)), token);

            return Ok(new
            {
                StatusCode = HttpStatusCode.OK,
                Result = new
                {
                    PersonId = result.PersonId,
                    DeviceId = result.DeviceId,
                    WarehouseId = result.WarehouseId,
                    ids_usr_sub = Guid.Empty,
                    push_token = Guid.Empty
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new InitDeviceLinkResponse { StatusCode = HttpStatusCode.InternalServerError, Error = ex });
        }
    }
    [HttpPost("CompleteLink")]
    public async Task<IActionResult> CompleteLink([FromBody] CompleteLinkRequest request, CancellationToken token = default)
    {
        try
        {
            /// todo:   validate fully populated device-dto, update to database & update device status to active!
            var result = await _mediator.Send(new Domain.Models.CompleteLinkCommand(request), token);

            return Ok(new CompleteLinkResponse { Response = result, StatusCode = HttpStatusCode.OK });
        }
        catch (Exception ex)
        {
            return BadRequest(new CompleteLinkResponse { StatusCode = HttpStatusCode.InternalServerError, Error = ex });
        }
    }
}
