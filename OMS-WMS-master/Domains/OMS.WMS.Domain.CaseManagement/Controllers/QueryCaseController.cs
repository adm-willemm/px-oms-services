using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Domain.CaseManagement.Data.Commands;
using OMS.WMS.Domain.CaseManagement.Data.Repositories;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OMS.WMS.Domain.CaseManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QueryCaseController : ControllerBase
    {
        private readonly ICaseManagementRepository caseManagementRepository;

        public QueryCaseController(Data.Repositories.ICaseManagementRepository icmr)
        {
            this.caseManagementRepository = icmr;
        }

        [HttpGet("GetCRMCaseStatuses")]
        public async Task<IActionResult> GetCRMCaseStatuses()
        {
            try
            {
                var data = await caseManagementRepository.GetCRMCaseStatuses();

                return await Utilities.ResponseHandler.Success(data);
            }
            catch (Exception ex)
            {
                return await Utilities.ResponseHandler.BadRequest(ex);
            }
        }
        [HttpGet("GetCRMCaseTypes")]
        public async Task<IActionResult> GetCRMCaseTypes()
        {
            try
            {
                var data = await caseManagementRepository.GetCRMCaseTypes();

                return await Utilities.ResponseHandler.Success(data);
            }
            catch (Exception ex)
            {
                return await Utilities.ResponseHandler.BadRequest(ex);
            }
        }
        [HttpGet("GetCRMCases")]
        public async Task<IActionResult> GetCRMCases()
        {
            try
            {
                var data = await caseManagementRepository.GetAllAsync();

                return await Utilities.ResponseHandler.Success(data);
            }
            catch (Exception ex)
            {
                return await Utilities.ResponseHandler.BadRequest(ex);
            }
        }
        [HttpGet("GetCRMCase({id})")]
        public async Task<IActionResult> GetCRMCase([FromQuery] string id)
        {
            try
            {
                var data = await caseManagementRepository.GetAsync(Guid.Parse(id));

                return await Utilities.ResponseHandler.Success(data);
            }
            catch (Exception ex)
            {
                return await Utilities.ResponseHandler.BadRequest(ex);
            }
        }
    }
}
