using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BuildingBlocks.Infrastructure.Helpers
{
    public static class FilterHelper 
    {
        public static dynamic GetContextArgumentToValidate(ActionExecutingContext context, dynamic id)
        {
            var args = context.ActionArguments;
            dynamic paramId = string.Empty; 

            if (args.Any() && args.Keys.Any())
            {
                paramId = args[args.Keys.SingleOrDefault(x => x.Equals(id))!]!;
            }

            string paramCheck = paramId.ToString();

            if (paramCheck.IsNullOrEmpty()) 
            {
                var response = new ObjectResult(new OMSResponse
                {
                    ResponseCode = ApiStatusConstants.UnprocessableEntity,
                    ResponseMessage = $"Please provide a {nameof(id)} to be validated."
                });
                context.Result = response;
            }

            return paramId; 
        }
    }
}
