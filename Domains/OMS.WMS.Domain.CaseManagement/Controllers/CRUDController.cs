using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OMS.WMS.Domain.CaseManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CRUDController : ControllerBase
{
    private readonly Data.Repositories.ICaseManagementRepository caseManagementRepository;
    private readonly Data.Commands.ICreateCaseCommandHandler createCaseCommandHandler;
    private readonly Data.Commands.IDeleteCaseCommandHandler deleteCaseCommandHandler;
    private readonly Data.Commands.IUpdateCaseCommandHandler updateCaseCommandHandler;

    public CRUDController(
                        Data.Repositories.ICaseManagementRepository icmr,
                        Data.Commands.ICreateCaseCommandHandler icch,
                        Data.Commands.IDeleteCaseCommandHandler idcch,
                        Data.Commands.IUpdateCaseCommandHandler iucch)
    {
        this.caseManagementRepository = icmr;
        this.createCaseCommandHandler = icch;
        this.deleteCaseCommandHandler = idcch;
        this.updateCaseCommandHandler = iucch;
    }

    [HttpPost("CreateCase")]
    public async Task<IActionResult> CreateCase([FromBody] Data.Commands.CRUDCaseCommand model)
    {
        try
        {
            var result = await createCaseCommandHandler.HandleAsync(model);
            var instance = await caseManagementRepository.GetAsync(result);

            return await Utilities.ResponseHandler.Success(new { newId = result, model = instance });
        }
        catch (Exception ex)
        {
            return await Utilities.ResponseHandler.BadRequest(ex);
        }
    }
    [HttpPost("DeleteCase")]
    public async Task<IActionResult> DeleteCase([FromBody] Data.Commands.CRUDCaseCommand model)
    {
        try
        {
            var result = await deleteCaseCommandHandler.HandleAsync(model);

            return await Utilities.ResponseHandler.Success(result);
        }
        catch (Exception ex)
        {
            return await Utilities.ResponseHandler.BadRequest(ex);
        }
    }
    [HttpPost("UpdateCase")]
    public async Task<IActionResult> UpdateCase([FromBody] Data.Commands.CRUDCaseCommand model)
    {
        try
        {
            var result = await updateCaseCommandHandler.HandleAsync(model);

            return await Utilities.ResponseHandler.Success(result);
        }
        catch (Exception ex)
        {
            return await Utilities.ResponseHandler.BadRequest(ex);
        }
    }

}
