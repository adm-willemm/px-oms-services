using Microsoft.AspNetCore.Mvc;

namespace BuildingBlocks.Infrastructure.ValidationManager
{
    public interface IValidationExceptionHandler
    {
        IActionResult HandleValidationErrors(List<string> errors);
    }
}
