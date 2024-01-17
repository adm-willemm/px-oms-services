
using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Workflow.Domain.Models.Handlers;

public class ProcessCompanyWorkflowCommandHandler : IRequestHandler<Commands.ProcessCompanyWorkflowCommand, BuildingBlocks.Domain.Models.Response.OMSResponse>
{
    private readonly Services.ICompanyWorkflowService _companyWorkflowService;
    public ProcessCompanyWorkflowCommandHandler(Services.ICompanyWorkflowService compWfSvc)
    {
        _companyWorkflowService = compWfSvc;
    }

    public async Task<BuildingBlocks.Domain.Models.Response.OMSResponse> Handle(Commands.ProcessCompanyWorkflowCommand cmd, CancellationToken cancellationToken)
    {
        if (await _companyWorkflowService.ProcessWorkflow(cmd, cancellationToken))
            return OMSResponse.CustomResponse(true);

        return OMSResponse.CustomResponse(false);
    }
}
