using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OMS.WMS.CaseManagement.Api.Filters
{
    public class ValidateCaseExistsFilter : IAsyncActionFilter
    {
        private readonly ICrmCaseService _caseMgtSvc;
        public ValidateCaseExistsFilter(ICrmCaseService caseManagementService)
        {
            _caseMgtSvc = caseManagementService;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            string caseId = FilterHelper.GetContextArgumentToValidate(context, "CaseId").ToString();

            var crmCase = await _caseMgtSvc.GetCaseByIdAsync(Guid.Parse(caseId));
            if (crmCase.IsNull())
            {
                var response = new ObjectResult(new OMSResponse
                {
                    Status = false,
                    ResponseCode = ApiStatusConstants.UnprocessableEntity,
                    ResponseMessage = $"Case with {nameof(caseId)}: {caseId} doesn't exist in the database.",
                    ResponseData = null
                })
                {
                    StatusCode = ApiStatusConstants.UnprocessableEntity
                };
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
