using BuildingBlocks.Domain.Constants;

namespace OMS.WMS.UserProfile.Api.Controllers;

using Service.Infrastructure.Queries.CrmPerson;
using Service.Models.Input;
using Service.Models.Output;
using Utilities.Service.Extensions;

//[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PersonController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    public PersonController(
                IMediator mediator,
                IConfiguration configuration)
    {
        _mediator = mediator;
        _configuration = configuration;
    }

    [HttpPost("UploadDocument")]
    public async Task<IActionResult> UploadDocument([FromForm] Utilities.Service.Models.DocumentStorageRequest request)
    {
        request.StorageContext = "persons";
        return await Task.FromResult(BadRequest(new NotSupportedException("Persons document uploads not supported yet!")));
    }
    /// <summary>
    /// Get a Person by its ID.
    /// </summary>
    /// <param name="Id">The ID of the Person.</param>
    /// <returns>The Person.</returns>
    [HttpGet("GetPersonById")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
    [ProducesResponseType(typeof(PersonsOutputModel), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPersonById([FromQuery] Guid Id)
    {
        var data = await _mediator.Send(new GetPersonByIdQuery(Id));
        return StatusCode(data.ResponseCode, data); 
    }


    /// <summary>
    /// Get Persons by filters.
    /// </summary>
    /// <param name="request">The persons filter request.</param>
    /// <returns>The paginated Persons.</returns>
    [HttpGet("GetPersonsByFilter")] 
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
    [ProducesResponseType(typeof(PersonsOutputPaginatedData), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPersonsByFilter([FromQuery] GetPersonsByFiltersInputModel request)
    {
        var data = await _mediator.Send(new GetPersonsFilterQuery(request));
        return StatusCode(data.ResponseCode, data);
    } 
}
