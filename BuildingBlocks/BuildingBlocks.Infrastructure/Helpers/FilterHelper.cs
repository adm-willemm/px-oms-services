using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Reflection;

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
                var values = args.Values.FirstOrDefault();

                Type type = values.GetType();
                PropertyInfo propertyInfo = type.GetProperty(id);

                paramId = propertyInfo.GetValue(values);
                //paramId = values.;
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
