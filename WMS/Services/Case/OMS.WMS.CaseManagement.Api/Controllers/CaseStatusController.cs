using Mapster;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;
using OMS.WMS.CaseManagement.Api.Responses;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CaseStatusController : ControllerBase
    {
        private readonly ICaseManagementRepository caseManagementRepository;

        public CaseStatusController(ICaseManagementRepository repository) 
        {
            caseManagementRepository = repository;
        }

        [HttpGet("GetCRMCaseStatuses")]
        public async Task<IActionResult> GetCRMCaseStatuses()
        {
            try
            {
                var data = await caseManagementRepository.GetCRMCaseStatuses();

                var response = data.Adapt<List<CrmCaseStatusOutputModel>>();

                return await ResponseHandler.Success(response);
            }
            catch (Exception ex)
            {
                return await ResponseHandler.BadRequest(ex);
            }
        }
    }
}
