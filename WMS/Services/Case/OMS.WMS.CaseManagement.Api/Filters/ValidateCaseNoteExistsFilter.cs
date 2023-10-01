using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OMS.WMS.CaseManagement.Api.Filters
{
    public class ValidateCaseNoteExistsFilter : IAsyncActionFilter
    {
        private readonly ICrmCaseNoteService _caseNoteSvc;
        public ValidateCaseNoteExistsFilter(ICrmCaseNoteService caseNoteSvc)
        {
            _caseNoteSvc = caseNoteSvc;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        { 
            string noteId = FilterHelper.GetContextArgumentToValidate(context, "NoteId").ToString();

            var crmCaseNote = await _caseNoteSvc.GetCaseNoteByIdAsync(Guid.Parse(noteId));
            if (crmCaseNote.IsNull())
            {
                var response = new ObjectResult(new OMSResponse
                {
                    Status = false,
                    ResponseCode = ApiStatusConstants.UnprocessableEntity,
                    ResponseMessage = $"Case Note with {nameof(noteId)}: {noteId} doesn't exist in the database.",
                    ResponseData = null
                })
                {
                    StatusCode = ApiStatusConstants.UnprocessableEntity
                };
                context.Result = response;
            }
            else
            {
                context.HttpContext.Items.Add("crmCaseNote", crmCaseNote);
                await next();
            }
        }
    }
}
