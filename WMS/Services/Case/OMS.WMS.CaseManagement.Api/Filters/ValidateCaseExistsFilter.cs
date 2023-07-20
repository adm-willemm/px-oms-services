using BuildingBlocks.Infrastructure.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OMS.WMS.CaseManagement.Api.Filters
{
    public class ValidateCaseExistsFilter : IAsyncActionFilter
    {
        private readonly ICaseManagementService _caseMgtSvc;
        public ValidateCaseExistsFilter(ICaseManagementService caseManagementService)
        {
            _caseMgtSvc = caseManagementService;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            string caseId = FilterHelper.GetContextArgumentToValidate(context, "caseId").ToString();

            var crmCase = await _caseMgtSvc.GetCaseByIdAsync(caseId);
            if (!crmCase.Status)
            {
                var response = new ObjectResult(new OMSResponse
                {
                    Status = crmCase.Status,
                    ResponseCode = crmCase.ResponseCode,
                    ResponseMessage = $"Case with {nameof(caseId)}: {caseId} doesn't exist in the database.",
                    ResponseData = crmCase.ResponseData
                });
                context.Result = response;
            }
            else
            {
                context.HttpContext.Items.Add("crmCase", crmCase);
                await next();
            }
        }
    }
}
