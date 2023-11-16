using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;
using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;
using OMS.WMS.CaseManagement.Service.Models.Input;
using OMS.WMS.CaseManagement.Service.Models.Output;
using OMS.WMS.Utilities.Service.Extensions;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CaseController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;

        public CaseController(
                    IMediator mediator,
                    IConfiguration configuration)
        {
            _mediator = mediator;
            _configuration = configuration;
        }

        [HttpPost("UploadDocument")]
        public async Task<IActionResult> UploadDocument([FromForm] Utilities.Service.Models.DocumentStorageRequest request)
        {
            request.StorageContext = "crm-cases";
            //  todo:   validate - reference-id is not empty & also storage-context to be one of the two supported types(dir-paths)!
            //  build root path for ../docs-root-path/companies/{company-id}/
            request.RootPath = request.ReferenceId.EnsureDirPathExists(_configuration.GetValue<string>("docs-root-path"), request.StorageContext.Trim().ToLower());
            var response = await _mediator.Send(new Utilities.Service.Infrastructure.Commands.UploadDocumentCommand(request) { });

            return StatusCode(ApiStatusConstants.OK, response);
        }
        /// <summary>
        /// Creates case details.
        /// </summary>
        /// <param name="request">The request body containing case details.</param>
        /// <returns>The result of case creation.</returns>
        [HttpPost("CreateCase")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateCase([FromBody] CreateCaseRequest request)
        {
            var caseDetailsInput = request.Adapt<CreateCaseInputModel>();
            var data = await _mediator.Send(new CreateCaseCommand(caseDetailsInput));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Update case details. 
        /// </summary>
        /// <param name="request">The request body containing case details.</param>
        /// <returns>The result of case creation.</returns>
        [HttpPut("UpdateCase")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ServiceFilter(typeof(ValidateCaseExistsFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCase([FromBody] UpdateCaseRequest request)
        {
            var caseDetailsInput = request.Adapt<UpdateCaseInputModel>();
            var data = await _mediator.Send(new UpdateCaseCommand(caseDetailsInput));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Assigns Case to team and user
        /// </summary>
        /// <param name="request">The request body containing case assign.</param>
        /// <returns>The result of case deletion.</returns>
        [HttpDelete("DeleteCase")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ServiceFilter(typeof(ValidateCaseExistsFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteCase([FromQuery] DeleteCaseRequest request)
        {
            var model = request.Adapt<DeleteCaseInputModel>();
            var data = await _mediator.Send(new DeleteCaseCommand(model));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get CRM cases by filters.
        /// </summary>
        /// <param name="request">The case filter request.</param>
        /// <returns>The paginated CRM cases.</returns>
        [HttpGet("GetCasesByFilters")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(CrmCaseOutputPaginatedData), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCrmCasesByFilters([FromQuery] GetCaseByFiltersInputModel request)
        {
            var data = await _mediator.Send(new GetCasesFilterQuery(request));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get a CRM case by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM case.</param>
        /// <returns>The CRM case.</returns>
        [HttpGet("GetCaseById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        [ProducesResponseType(typeof(CrmCaseOutputModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCrmCaseById([FromQuery] Guid Id)
        {
            var data = await _mediator.Send(new GetCaseByIdQuery(Id));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Assigns Case to team
        /// </summary>
        /// <param name="request">The request body containing case assign.</param>
        /// <returns>The result of case assignment.</returns>
        [HttpPost("AssignCaseToTeam")]
        [ServiceFilter(typeof(ValidationFilter))]
        [ServiceFilter(typeof(ValidateCaseExistsFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AssignCaseToTeam([FromBody] AssignCaseToTeamRequest request)
        {
            var model = request.Adapt<AssignCaseToTeamInputModel>();
            var data = await _mediator.Send(new AssignCaseToTeamCommand(model));

            HttpContext.Response.OnCompleted(async () =>
            {
                await CreateJobCard(request.CaseId.ToGuid()); 
            });

            return StatusCode(data.ResponseCode, data);
        }

        // <summary>
        /// Assigns Case to user
        /// </summary>
        /// <param name="request">The request body containing case assign.</param>
        /// <returns>The result of case assignment.</returns>
        [HttpPost("AssignCaseToUser")] 
        [ServiceFilter(typeof(ValidationFilter))]
        [ServiceFilter(typeof(ValidateCaseExistsFilter))]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(OMSResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AssignCaseToUser([FromBody] AssignCaseToUserRequest request)
        {
            var model = request.Adapt<AssignCaseToUserInputModel>();
            var data = await _mediator.Send(new AssignCaseToUserCommand(model));

            HttpContext.Response.OnCompleted( async () =>
            {
                await CreateJobCard(request.CaseId.ToGuid());
            });

            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet, Route("ExportCrmCases")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)] 
        public async Task<IActionResult> ExportCrmCases([FromQuery] CaseCsvExportInputModel request)  
        {
            var response = await _mediator.Send(new GetCasesExportFilterQuery(request));
            return File(response.Content!, response.ContentType!, response.FileName); 
        }

        #region Private Methods
        private async Task CreateJobCard(Guid caseId)
        {
            if (HttpContext.Response.StatusCode == ApiStatusConstants.OK)
            {
                var data = await _mediator.Send(new GetCaseByIdQuery(caseId));
                CrmCaseOutputModel? crmCase = data.ResponseData as CrmCaseOutputModel;
                var model = crmCase?.Adapt<CreateJobCardInputModel>();

                if (model.IsNotNull())
                {
                    model.JobCardCaseDetail = crmCase?.Adapt<CrmJobCardCaseDetail>();
                }
                await _mediator.Send(new CreateJobCardCommand(model!));
            }
        } 
        #endregion

        /// Get a CRM case Overview by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM case.</param>
        /// <returns>The CRM case Overview.</returns>
        //[HttpGet("GetCaseOverviewByCaseId")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OMSResponse))]
        //[ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(OMSResponse))]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CrmCaseOverviewOutputModel))]
        //public async Task<IActionResult> GetCaseOverviewById([FromQuery] Guid CaseId)
        //{
        //    var data = await _caseManagementService.GetCaseOverviewByIdAsync(CaseId);
        //    return StatusCode(data.ResponseCode, data);
        //}
    }
}
