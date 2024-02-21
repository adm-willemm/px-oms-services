
namespace OMS.WMS.Utilities.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PersonAccessController : ControllerBase
{
    private readonly MediatR.IMediator _mediator;
    public PersonAccessController(MediatR.IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// get list of persons to manage access for
    /// </summary>
    /// <param name="request"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    [HttpPost("GetPersons")]
    public async Task<IActionResult> GetPersons([FromBody] BuildingBlocks.Domain.Models.Request.GetPersonsRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Service.Infrastructure.Queries.GetPersonsQuery(request, token));
        return StatusCode(response.ResponseCode, response);
    }
    /// <summary>
    /// get list of persons to manage access for
    /// </summary>
    /// <param name="request"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    [HttpPost("UpdatePersonSub")]
    public async Task<IActionResult> UpdatePersonSub([FromBody] BuildingBlocks.Domain.Models.Request.UpdatePersonSubRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Service.Infrastructure.Commands.UpdatePersonSubCommand(request, token));
        return StatusCode(ApiStatusConstants.OK, response);
    }
    /// <summary>
    /// get access-list for specified person-id
    /// </summary>
    /// <param name="request"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    [HttpPost("GetPersonAccessList")]
    public async Task<IActionResult> GetPersonAccessList([FromBody] BuildingBlocks.Domain.Models.Request.GetPersonAccessListRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Service.Infrastructure.Queries.GetPersonAccessListQuery(request, token));
        return StatusCode(response.ResponseCode, response);
    }
    /// <summary>
    /// modify access-list for specified person-id
    /// </summary>
    /// <param name="request"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    [HttpPost("ModifyForPerson")]
    public async Task<IActionResult> ModifyForPerson([FromBody] Service.Models.PersonAccessModifyRequest request, CancellationToken token = default)
    {
        var response = await _mediator.Send(new Service.Infrastructure.Commands.ModifyPersonAccessCommand(request), token);
        return StatusCode(response.ResponseCode, response);
    }
}
