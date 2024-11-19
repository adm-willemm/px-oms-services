
namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class ProcessCRMCaseWorkflowHandler : MediatR.IRequestHandler<Commands.ProcessCRMCaseWorkflowCommand, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.ICRMCaseWorkflowService _crmCaseWorkflowService;
    public ProcessCRMCaseWorkflowHandler(Services.ICRMCaseWorkflowService crmwfsvc)
    {
        _crmCaseWorkflowService = crmwfsvc;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Commands.ProcessCRMCaseWorkflowCommand cmd, CancellationToken token)
    {
        //  get crm-case being processed & the workflow step (action-id) being executed!
        var result = await _crmCaseWorkflowService.ProcessWorkflow(cmd);
        if (result != null)
            return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(true, result);

        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(false);
    }
}