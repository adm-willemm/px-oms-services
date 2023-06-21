using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Domain.CaseManagement.Data.Repositories;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OMS.WMS.Domain.CaseManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CaseHandlingController : ControllerBase
{
    private readonly Data.Commands.IActionCaseCommandHandler actionCaseCommandHandler;

    public CaseHandlingController(Data.Commands.IActionCaseCommandHandler iacch)
    {
        this.actionCaseCommandHandler = iacch;
    }

    [HttpPost("ActionCase")]
    public async Task<IActionResult> ActionCase([FromBody] Data.Commands.ActionCaseCommand model)
    {
        try
        {
            var result = await actionCaseCommandHandler.HandleAsync(model);

            return await Utilities.ResponseHandler.Success(result);
        }
        catch (Exception ex)
        {
            return await Utilities.ResponseHandler.BadRequest(ex);
        }
    }
}
