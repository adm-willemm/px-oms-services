
namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class ProcessJobCardWorkflowHandler : MediatR.IRequestHandler<Commands.ProcessJobCardWorkflowCommand, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.IJobCardWorkflowService _jobCardWorkflowService;
    public ProcessJobCardWorkflowHandler(Services.IJobCardWorkflowService jcwfsvc)
    {
        _jobCardWorkflowService = jcwfsvc;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Commands.ProcessJobCardWorkflowCommand cmd, CancellationToken token)
    {
        //  get job-card being processed & the workflow step (action-id) being executed!
        var result = await _jobCardWorkflowService.ProcessWorkflow(cmd);
        if (result != null)
            return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(true, result);

        return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(false);
    }
}