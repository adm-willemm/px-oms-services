using BuildingBlocks.Infrastructure.ValidationManager.Interface;
using Microsoft.AspNetCore.Mvc;

namespace BuildingBlocks.Infrastructure.ValidationManager.Manager
{
    public class ValidationExceptionHandler : IValidationExceptionHandler
    {
        public IActionResult HandleValidationErrors(List<string> errors)
        {
            return new BadRequestObjectResult(errors);
        }
    }


}
