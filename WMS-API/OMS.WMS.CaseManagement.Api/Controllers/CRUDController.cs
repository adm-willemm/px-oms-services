using Microsoft.AspNetCore.Mvc;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OMS.WMS.CaseManagement.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CRUDController : ControllerBase
{
    private readonly ICaseManagementRepository caseManagementRepository;
    private readonly ICreateCaseCommandHandler createCaseCommandHandler;
    private readonly IDeleteCaseCommandHandler deleteCaseCommandHandler;
    private readonly IUpdateCaseCommandHandler updateCaseCommandHandler;

    public CRUDController(
                        ICaseManagementRepository icmr,
                        ICreateCaseCommandHandler icch,
                        IDeleteCaseCommandHandler idcch,
                        IUpdateCaseCommandHandler iucch)
    {
        caseManagementRepository = icmr;
        createCaseCommandHandler = icch;
        deleteCaseCommandHandler = idcch;
        updateCaseCommandHandler = iucch;
    }

    [HttpPost("CreateCase")]
    public async Task<IActionResult> CreateCase([FromBody] CRUDCaseCommand model)
    {
        try
        {
            var result = await createCaseCommandHandler.HandleAsync(model);
            var instance = await caseManagementRepository.GetAsync(result);

            return await ResponseHandler.Success(new { newId = result, model = instance });
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }
    [HttpPost("DeleteCase")]
    public async Task<IActionResult> DeleteCase([FromBody] CRUDCaseCommand model)
    {
        try
        {
            var result = await deleteCaseCommandHandler.HandleAsync(model);

            return await ResponseHandler.Success(result);
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }
    [HttpPost("UpdateCase")]
    public async Task<IActionResult> UpdateCase([FromBody] CRUDCaseCommand model)
    {
        try
        {
            var result = await updateCaseCommandHandler.HandleAsync(model);

            return await ResponseHandler.Success(result);
        }
        catch (Exception ex)
        {
            return await ResponseHandler.BadRequest(ex);
        }
    }

}
