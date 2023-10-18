using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;
using OMS.WMS.CaseManagement.Service.Models.Input;
using OMS.WMS.CaseManagement.Service.Models.Output;
using OMS.WMS.JobCardManagement.Api.Filters;
using OMS.WMS.JobCardManagement.Api.Request;
using OMS.WMS.JobCardManagement.Service.Infrastructure.Queries.CrmJobCard;

namespace OMS.WMS.JobCardManagement.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class JobCardController : ControllerBase
    {
        private readonly IMediator _mediator;

        public JobCardController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates jobCard details.
        /// </summary>
        /// <param name="request">The request body containing jobCard details.</param>
        /// <returns>The result of jobCard creation.</returns>
        //[HttpPost("CreateJobCard")]
        //[ServiceFilter(typeof(ValidationFilter))]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status201Created)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status409Conflict)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        //[ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        //public async Task<IActionResult> CreateJobCard([FromBody] CreateJobCardRequest request)
        //{
        //    var jobCardDetailsInput = request.Adapt<CreateJobCardInputModel>();
        //    var data = await _mediator.Send(new CreateJobCardCommand(jobCardDetailsInput));
        //    return StatusCode(data.ResponseCode, data);
        //}

        /// <summary>
        /// Update jobCard details. 
        /// </summary>
        /// <param name="request">The request body containing jobCard details.</param>
        /// <returns>The result of jobCard creation.</returns>
        //[HttpPut("UpdateJobCard")]
        //[ServiceFilter(typeof(ValidationFilter))]
        //[ServiceFilter(typeof(ValidateJobCardExistsFilter))]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        //public async Task<IActionResult> UpdateJobCard([FromBody] UpdateJobCardRequest request)
        //{
        //    var jobCardDetailsInput = request.Adapt<UpdateJobCardInputModel>();
        //    var data = await _mediator.Send(new UpdateJobCardCommand(jobCardDetailsInput));
        //    return StatusCode(data.ResponseCode, data);
        //}

        /// <summary>
        /// Get a CRM jobCard by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM jobCard.</param>
        /// <returns>The CRM jobCard.</returns>
        [HttpGet("GetJobCardById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(JobCardOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCrmJobCardById([FromQuery] Guid Id)
        {
            var data = await _mediator.Send(new GetJobCardByIdQuery(Id));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get CRM jobCards by filters.
        /// </summary>
        /// <param name="request">The jobCard filter request.</param>
        /// <returns>The paginated CRM jobCards.</returns>
        [HttpGet("GetJobCardsByFilters")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(JobCardOutputPaginatedData), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCrmJobCardsByFilters([FromQuery] GetJobCardByFiltersInputModel request)
        {
            var data = await _mediator.Send(new GetJobCardsFilterQuery(request));
            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet, Route("ExportJobCards")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportJobCards([FromQuery] JobCardCsvExportInputModel request)
        {
            var response = await _mediator.Send(new GetJobCardsExportFilterQuery(request));
            return File(response.Content!, response.ContentType!, response.FileName); 
        }

        /// <summary>
        /// Assigns JobCard to team and user
        /// </summary>
        /// <param name="request">The request body containing jobCard assign.</param>
        /// <returns>The result of jobCard deletion.</returns>
        [HttpDelete("DeleteJobCard")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ServiceFilter(typeof(ValidateJobCardExistsFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteJobCard([FromQuery] DeleteJobCardRequest request)
        {
            var model = request.Adapt<DeleteJobCardInputModel>();
            var data = await _mediator.Send(new DeleteJobCardCommand(model));
            return StatusCode(data.ResponseCode, data);
        }


        //// <summary>
        ///// Assigns JobCard to user
        ///// </summary>
        ///// <param name="request">The request body containing jobCard assign.</param>
        ///// <returns>The result of jobCard assignment.</returns>
        //[HttpPost("AssignJobCardToUser")] 
        //[ServiceFilter(typeof(ValidationFilter))]
        //[ServiceFilter(typeof(ValidateJobCardExistsFilter))]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        //public async Task<IActionResult> AssignJobCardToUser([FromBody] AssignJobCardToUserRequest request)
        //{
        //    var model = request.Adapt<AssignJobCardToUserInputModel>();
        //    var data = await _mediator.Send(new AssignJobCardToUserCommand(model)); 
        //    return StatusCode(data.ResponseCode, data);
        //}


        /// <summary>
        /// Assigns JobCard to team and user
        /// </summary>
        /// <param name="request">The request body containing jobCard assign.</param>
        /// <returns>The result of jobCard assignment.</returns>
        //[HttpPost("AssignJobCard")]
        //[ServiceFilter(typeof(ValidationFilter))]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        //[ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        //public async Task<IActionResult> AssignJobCard([FromBody] AssignJobCardDto request)
        //{
        //    var model = request.Adapt<AssignJobCardInputModel>();
        //    var data = await _jobCardManagementService.AssignJobCardAsync(model);
        //    return StatusCode(data.ResponseCode, data);
        //}
    }
}
