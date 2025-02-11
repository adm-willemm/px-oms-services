using Azure.Core;
using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;
using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;
using OMS.WMS.CaseManagement.Service.Models.Input;
using OMS.WMS.CaseManagement.Service.Models.Output;
using OMS.WMS.Company.Data.Requests;
using OMS.WMS.Company.Service.Query.Retailer;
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

        /// <summary>
        /// Creates case details.
        /// </summary>
        /// <param name="request">The request body containing case details.</param>
        /// <returns>The result of case creation.</returns>
        [HttpPost("CreateCase")]        
        public async Task<IActionResult> CreateCase([FromBody] CreateCaseRequest request)
        {
            //var response = await _mediator.Send(new CreateCaseCommand(request.Adapt<CreateCaseCommand>()));
            var caseDetailsInput = request.Adapt<CreateCaseInputModel>();
            var response = await _mediator.Send(new CreateCaseCommand(caseDetailsInput));
            return StatusCode(200, response) ;
            
            //return StatusCode(response.ResponseCode, response);
            //var data = await _mediator.Send(new CreateCaseCommand(caseDetailsInput));
            //return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Update case details. 
        /// </summary>
        /// <param name="request">The request body containing case details.</param>
        /// <returns>The result of case creation.</returns>
        [HttpPut("UpdateCase")]        
        public async Task<IActionResult> UpdateCase([FromBody] CRMCaseDto request)
        {
            var caseDetailsInput = request.Adapt<UpdateCaseInputModel>();
            var data = await _mediator.Send(new UpdateCaseCommand(request));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Assigns Case to team and user
        /// </summary>
        /// <param name="request">The request body containing case assign.</param>
        /// <returns>The result of case deletion.</returns>
        [HttpDelete("DeleteCase")]        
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
        [HttpPost("GetCRMCases")]
        public async Task<IActionResult> GetCRMCases([FromBody] GetCRMCasesRequest request, CancellationToken token = default)
        {
            var data = await _mediator.Send(new GetAllCRMCasesQuery(request.Pagination, request.Filter), token);
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Get a CRM case by its ID.
        /// </summary>
        /// <param name="Id">The ID of the CRM case.</param>
        /// <returns>The CRM case.</returns>
        [HttpGet("GetCaseById/{id}")]
        public async Task<IActionResult> GetCrmCaseById(Guid id)
        {
            var data = await _mediator.Send(new GetCaseByIdQuery(id));
            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Assigns Case to team
        /// </summary>
        /// <param name="request">The request body containing case assign.</param>
        /// <returns>The result of case assignment.</returns>
        [ServiceFilter(typeof(ValidateCaseExistsFilter))]
        [HttpPost("AssignCaseToTeam")]
        public async Task<IActionResult> AssignCaseToTeam([FromBody] AssignCaseToTeamRequest request)
        {
            var model = request.Adapt<AssignCaseToTeamInputModel>();
            var data = await _mediator.Send(new AssignCaseToTeamCommand(model));

            //HttpContext.Response.OnCompleted(async () =>
            //{
            //    await CreateJobCard(request.CaseId.ToGuid()); 
            //});

            return StatusCode(data.ResponseCode, data);
        }

        // <summary>
        /// Assigns Case to user
        /// </summary>
        /// <param name="request">The request body containing case assign.</param>
        /// <returns>The result of case assignment.</returns>
        [ServiceFilter(typeof(ValidateCaseExistsFilter))]
        [HttpPost("AssignCaseToUser")] 
        public async Task<IActionResult> AssignCaseToUser([FromBody] AssignCaseToUserRequest request)
        {
            var model = request.Adapt<AssignCaseToUserInputModel>();
            var data = await _mediator.Send(new AssignCaseToUserCommand(model));

            //Why are we creating a job card here?
            //HttpContext.Response.OnCompleted( async () =>
            //{
            //    await CreateJobCard(request.CaseId.ToGuid());
            //});

            return StatusCode(data.ResponseCode, data);
        }

        // <summary>
        /// Remove User From Case
        /// </summary>
        /// <param name="request">The request body containing case assigned.</param>
        /// <returns>The result of case user removal.</returns>
        [ServiceFilter(typeof(ValidateCaseExistsFilter))]
        [HttpPost("RemoveUserFromCase")]
        public async Task<IActionResult> RemoveUserFromCase([FromBody] RemoveUserFromCaseRequest request)
        {
            var model = request.Adapt<RemoveUserFromCaseInputModel>();
            var data = await _mediator.Send(new RemoveUserFromCaseCommand(model));

            return StatusCode(data.ResponseCode, data);
        }

        [HttpGet, Route("ExportCrmCases")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)] 
        public async Task<IActionResult> ExportCrmCases([FromQuery] CaseCsvExportInputModel request)  
        {
            var response = await _mediator.Send(new GetCasesExportFilterQuery(request));
            return File(response.Content!, response.ContentType!, response.FileName); 
        }

        [HttpPost, Route("GetAllCRMCaseDocuments")]
        public async Task<IActionResult> GetAllCRMCaseDocuments([FromBody] GetCrmDocumentsRequest request, CancellationToken token = default)
        {
            var response = await _mediator.Send(new GetAllCRMCaseDocumentsQuery(request.Pagination, request.Filter), token);;
            return StatusCode(response.ResponseCode, response);
        }        
        #region Private Methods
        private async Task CreateJobCard(Guid caseId)
        {
            if (HttpContext.Response.StatusCode == ApiStatusConstants.OK)
            {
                var data = await _mediator.Send(new GetCaseByIdQuery(caseId));
                CRMCase? crmCase = data.ResponseData as CRMCase;
                var model = crmCase?.Adapt<CreateJobCardInputModel>();

                if (model.IsNotNull())
                {
                    model.JobCardCaseDetail = crmCase?.Adapt<CrmJobCardCaseDetail>();
                }
                await _mediator.Send(new CreateJobCardCommand(model!));
            }
        }

        // <summary>
        /// Cancel Case
        /// </summary>
        /// <param name="request">The request body containing a case to cancel.</param>
        /// <returns>The result of case cancellation.</returns>
        [ServiceFilter(typeof(ValidateCaseExistsFilter))]
        [HttpPost("CancelCase")]
        public async Task<IActionResult> CancelCase([FromBody] CancelCaseRequest request)
        {
            var model = request.Adapt<CancelCaseInputModel>();
            var data = await _mediator.Send(new CancelCaseCommand(model));

            return StatusCode(data.ResponseCode, data);
        }

        // <summary>
        /// Close Case
        /// </summary>
        /// <param name="request">The request body containing a case to close.</param>
        /// <returns>The result of case closure.</returns>
        [ServiceFilter(typeof(ValidateCaseExistsFilter))]
        [HttpPost("CloseCase")]
        public async Task<IActionResult> CloseCase([FromBody] CloseCaseRequest request)
        {
            var model = request.Adapt<CloseCaseInputModel>();
            var data = await _mediator.Send(new CloseCaseCommand(model));

            return StatusCode(data.ResponseCode, data);
        }

        /// <summary>
        /// Creates sales lead.
        /// </summary>
        /// <param name="request">The request body containing sales lead, crm case and job card information.</param>
        /// <returns>The result of sales lead creation.</returns>
        [HttpPost("CreateSalesLead")]
        public async Task<IActionResult> CreateSalesLead([FromBody] CreateSalesLeadInput inputRequest)
        {
            var response = await _mediator.Send(new CreateSalesLeadCommand(inputRequest));
            return StatusCode(200, response);
        }

        [HttpGet, Route("GetCrmCaseStatusCountByRegionId/{id}")]
        public async Task<IActionResult> GetCrmCaseStatusCountByRegionId(Guid id)
        {
            var response = await _mediator.Send(new GetCrmCaseStatusCountByRegionIdQuery(id));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetCrmCaseStatusCountPerRegion")]
        public async Task<IActionResult> GetCrmCaseStatusCountPerRegion()
        {
            var response = await _mediator.Send(new GetCrmCaseStatusCountPerRegionQuery());
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetInternalCrmCaseStatusCountResponsePerOpenAssignedOverdueCategory")]
        public async Task<IActionResult> GetInternalCrmCaseStatusCountResponsePerOpenAssignedOverdueCategory()
        {
            var response = await _mediator.Send(new GetInternalCrmCaseStatusCountResponsePerOpenAssignedOverdueCategoryQuery());
            return StatusCode(response.ResponseCode, response);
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
