using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OMS.WMS.CaseManagement.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CaseHandlingController : ControllerBase
{
    private readonly IActionCaseCommandHandler actionCaseCommandHandler;

    public CaseHandlingController(IActionCaseCommandHandler iacch)
    {
        actionCaseCommandHandler = iacch;
    }

    [HttpPost("ActionCase")]
    public async Task<IActionResult> ActionCase([FromBody] ActionCaseCommand model)
    {
        try
        {
            var result = await actionCaseCommandHandler.HandleAsync(model);

            return await ResponseHandler.Success(result);
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }
}
