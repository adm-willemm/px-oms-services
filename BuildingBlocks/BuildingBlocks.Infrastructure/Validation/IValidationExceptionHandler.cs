using Microsoft.AspNetCore.Mvc;

namespace BuildingBlocks.Infrastructure.Validation
{
    public interface IValidationExceptionHandler
    {
        IActionResult HandleValidationErrors(List<string> errors);
    }
}
