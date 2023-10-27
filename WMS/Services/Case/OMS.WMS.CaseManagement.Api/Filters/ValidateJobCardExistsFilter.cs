using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OMS.WMS.CaseManagement.Api.Filters
{
    public class ValidateJobCardExistsFilter : IAsyncActionFilter
    {
        private readonly IJobCardService _caseMgtSvc;
        public ValidateJobCardExistsFilter(IJobCardService caseManagementService)
        {
            _caseMgtSvc = caseManagementService;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            string jobCardId = FilterHelper.GetContextArgumentToValidate(context, "JobCardId").ToString();

            var jobCard = await _caseMgtSvc.GetJobCardByIdAsync(Guid.Parse(jobCardId));
            if (jobCard.IsNull())
            {
                var response = new ObjectResult(new OMSResponse
                {
                    Status = false,
                    ResponseCode = ApiStatusConstants.UnprocessableEntity,
                    ResponseMessage = $"JobCard with {nameof(jobCardId)}: {jobCardId} doesn't exist in the database.",
                    ResponseData = null
                })
                {
                    StatusCode = ApiStatusConstants.UnprocessableEntity
                };
                context.Result = response;
            }
            else
            {
                context.HttpContext.Items.Add("jobCard", jobCard);
                await next();
            }
        }
    }
}
