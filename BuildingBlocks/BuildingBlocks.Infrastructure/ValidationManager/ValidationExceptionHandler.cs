using Microsoft.AspNetCore.Mvc;

namespace BuildingBlocks.Infrastructure.ValidationManager
{
    public class ValidationExceptionHandler : IValidationExceptionHandler
    {
        public IActionResult HandleValidationErrors(List<string> errors)
        {
            return new BadRequestObjectResult(errors);
        }
    }


}
