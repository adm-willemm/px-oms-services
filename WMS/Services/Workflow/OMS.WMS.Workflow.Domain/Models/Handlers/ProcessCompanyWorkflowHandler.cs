
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class ProcessCompanyWorkflowHandler : IRequestHandler<Commands.ProcessCompanyWorkflowCommand, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.ICompanyWorkflowService _companyWorkflowService;
    public ProcessCompanyWorkflowHandler(Services.ICompanyWorkflowService compWfSvc)
    {
        _companyWorkflowService = compWfSvc;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Commands.ProcessCompanyWorkflowCommand cmd, CancellationToken cancellationToken)
    {
        //  get stock-ticket being processed & the workflow step (action-id) being executed!
        var result = await _companyWorkflowService.ProcessWorkflow(cmd);
        if (result != null)
            return BuildingBlocks.Domain.Models.Response.OMSResponse.CustomResponse(true, result);

        return OMSResponse.CustomResponse(false);
    }
}
