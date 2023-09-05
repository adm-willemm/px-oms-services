using Microsoft.AspNetCore.Mvc;

namespace BuildingBlocks.Infrastructure.ValidationManager.Interface
{
    public interface IValidationExceptionHandler
    {
        IActionResult HandleValidationErrors(List<string> errors);
    }
}
