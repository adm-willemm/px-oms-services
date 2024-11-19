using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using MediatR;
using OMS.WMS.Workflow.Service.Command.CRMCaseWorkflow;
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Workflow.Domain.Services;
using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.Workflow.Service.Handler.CRMCaseWorkflow;

public class CreateCRMCaseWorkflowHandler : IRequestHandler<CreateCRMCaseWorkflowCommand, OMSResponse>
{
    private readonly ICRMCaseWorkflowService _crmCaseWorkflowService;
    public CreateCRMCaseWorkflowHandler(ICRMCaseWorkflowService crmCaseWorkflowService)
    {
        _crmCaseWorkflowService = crmCaseWorkflowService;
    }

    public async Task<OMSResponse> Handle(CreateCRMCaseWorkflowCommand command, CancellationToken cancellationToken)
    {
        command.model.IsActive = true;

        var instance = await _crmCaseWorkflowService.AddCRMCaseWorkflow(command.model.Adapt<BuildingBlocks.Domain.Entities.CRMCaseWorkflow>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}