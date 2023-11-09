using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using OMS.WMS.UserProfile.Service.Infrastructure.Queries.CrmPerson;
using OMS.WMS.UserProfile.Service.Models.Input;
using OMS.WMS.UserProfile.Service.Models.Output;

namespace OMS.WMS.UserProfile.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PersonController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PersonController(IMediator mediator)
        {
            _mediator = mediator;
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
}
