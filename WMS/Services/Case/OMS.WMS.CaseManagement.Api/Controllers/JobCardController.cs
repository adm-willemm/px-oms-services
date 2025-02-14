using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;
using OMS.WMS.CaseManagement.Service.Models.Input;
using OMS.WMS.CaseManagement.Service.Models.Output;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.CaseManagement.Api.Controllers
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


        [HttpPost, Route("GetJobCards")]
        public async Task<IActionResult> GetJobCards([FromBody] GetJobCardsRequest request, CancellationToken token = default)
        {
            var response = await _mediator.Send(new GetJobCardsQuery(request.Pagination, request.Filter), token);
            return StatusCode(response.ResponseCode, response);
        }

        /// <summary>
        /// Creates jobCard details.
        /// </summary>
        /// <param name="request">The request body containing jobCard details.</param>
        /// <returns>The result of jobCard creation.</returns>
        [HttpPost("CreateJobCard")]        
        public async Task<IActionResult> CreateJobCard([FromBody] CreateJobCardRequest request)
        {
            var jobCardDetailsInput = request.Adapt<CreateJobCardInputModel>();
            var data = await _mediator.Send(new CreateJobCardCommand(jobCardDetailsInput));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Update jobCard details. 
        /// </summary>
        /// <param name="request">The request body containing jobCard details.</param>
        /// <returns>The result of jobCard creation.</returns>
        [HttpPut("UpdateJobCard")]        
        public async Task<IActionResult> UpdateJobCard([FromBody] UpdateJobCardRequest request)
        {
            var jobCardDetailsInput = request.Adapt<UpdateJobCardInputModel>();
            var data = await _mediator.Send(new UpdateJobCardCommand(jobCardDetailsInput));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get a CRM jobCard by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM jobCard.</param>
        /// <returns>The CRM jobCard.</returns>
        [HttpGet("GetJobCardById/{id}")]        
        public async Task<IActionResult> GetCrmJobCardById(Guid id)
        {
            var data = await _mediator.Send(new GetJobCardByIdQuery(id));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get CRM jobCards by filters.
        /// </summary>
        /// <param name="request">The jobCard filter request.</param>
        /// <returns>The paginated CRM jobCards.</returns>
        //[HttpPost("GetJobCards")]        
        //public async Task<IActionResult> GetCrmJobCards([FromBody] GetJobCardByFiltersInputModel request)
        //{
        //    var data = await _mediator.Send(new GetJobCardsFilterQuery(request));
        //    return StatusCode(data.ResponseCode, data);
        //}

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
        public async Task<IActionResult> DeleteJobCard([FromQuery] DeleteJobCardRequest request)
        {
            var model = request.Adapt<DeleteJobCardInputModel>();
            var data = await _mediator.Send(new DeleteJobCardCommand(model));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Creates job Card operating time details.
        /// </summary>
        /// <param name="request">The request body containing job Card operating time details.</param>
        /// <returns>The result of job Card operating time creation.</returns>
        [HttpPost("CreateJobCardOperatingTime")]
        public async Task<IActionResult> CreateJobCardOperatingTime([FromBody] Service.Models.Input.CrmJobCardOperatingTime request)
        {
            var data = await _mediator.Send(new CreateJobCardOperatingTimeCommand(request));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Update job Card operating time details. 
        /// </summary>
        /// <param name="request">The request body containing job Card operating time details.</param>
        /// <returns>The result of job Card operating time update.</returns>
        [HttpPut("UpdateJobCardOperatingTime")]
        public async Task<IActionResult> UpdateJobCardOperatingTime([FromBody] Service.Models.Input.CrmJobCardOperatingTime request)
        {
            var data = await _mediator.Send(new UpdateJobCardOperatingTimeCommand(request));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get a CRM job Card operating time by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM jobCard.</param>
        /// <returns>The CRM jobCard operating time.</returns>
        [HttpGet("GetJobCardOperatingTimeById/{id}")]
        public async Task<IActionResult> GetJobCardOperatingTimeById(Guid id)
        {
            var data = await _mediator.Send(new GetJobCardOperatingTimeByIdQuery(id));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get a CRM job Card Audit History by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM jobCard.</param>
        /// <returns>The CRM jobCard Audit History.</returns>

        [HttpGet, Route("GetJobCardAuditById/{id}")]
        public async Task<IActionResult> GetJobCardAuditById(Guid id)
        {
            var response = await _mediator.Send(new GetJobCardAuditByIdQuery(id));
            return StatusCode(response.ResponseCode, response);
        }

        /// <summary>
        /// Get a Job Card Status Changes by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM jobCard.</param>
        /// <returns>The CRM Job Card Status Changes.</returns>

        [HttpGet, Route("GetJobCardStatusChangesById/{id}")]
        public async Task<IActionResult> GetJobCardStatusChangesById(Guid id)
        {
            var response = await _mediator.Send(new GetJobCardStatusChangesByIdQuery(id));
            return StatusCode(response.ResponseCode, response);
        }

        /// <summary>
        /// Get a Job Card Audit With Status Changes by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM jobCard.</param>
        /// <returns>The CRM Job Card Audit With Status Changes.</returns>

        [HttpGet, Route("GetJobCardAuditWithStatusChangesById/{id}")]
        public async Task<IActionResult> GetJobCardAuditWithStatusChangesById(Guid id)
        {
            var response = await _mediator.Send(new GetJobCardAuditWithStatusChangesByIdQuery(id));
            return StatusCode(response.ResponseCode, response);
        }

        /// <summary>
        /// Get Total Assigned Job Cards To FA by its assigned To FA (Field Agent) ID.
        /// </summary>
        /// <param name="Id">The ID of the FA (Field Agent).</param>
        /// <returns>The Job Cards Total.</returns>

        [HttpGet, Route("GetTotalAssignedJobCardsToFAById/{id}")]
        public async Task<IActionResult> GetTotalAssignedJobCardsToFAById(Guid id)
        {
            var response = await _mediator.Send(new GetTotalAssignedJobCardsToFAByIdQuery(id));
            return StatusCode(response.ResponseCode, response);
        }

        /// <summary>
        /// Verify Can Start New Job Card by its assigned To FA (Field Agent) ID.
        /// </summary>
        /// <param name="Id">The ID of the FA (Field Agent).</param>
        /// <returns>Can Start new Job Card True/False.</returns>

        [HttpGet, Route("VerifyCanStartNewJobCard/{assignedToFAId}")]
        public async Task<IActionResult> VerifyCanStartNewJobCard(Guid assignedToFAId)
        {
            var response = await _mediator.Send(new VerifyCanStartNewJobCardQuery(assignedToFAId));
            return StatusCode(response.ResponseCode, response);
        }

        /// <summary>
        /// Get a Job Card Documentss by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM jobCard.</param>
        /// <returns>The CRM Job Card Documents.</returns>

        [HttpGet, Route("GetAllJobCardDocumentsById/{id}")]
        public async Task<IActionResult> GetAllJobCardDocumentsById(Guid id)
        {
            var response = await _mediator.Send(new GetAllJobCardDocumentsByIdQuery(id));
            return StatusCode(response.ResponseCode, response);
        }
    }
}
