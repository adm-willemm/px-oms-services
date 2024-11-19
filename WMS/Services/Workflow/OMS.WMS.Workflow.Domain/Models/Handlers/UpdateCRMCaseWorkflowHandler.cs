using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Workflow.Domain.Services;
using OMS.WMS.Workflow.Service.Command.CRMCaseWorkflow;

namespace OMS.WMS.Workflow.Service.Handler.CRMCaseWorkflow;

public class UpdateCRMCaseWorkflowHandler : IRequestHandler<UpdateCRMCaseWorkflowCommand, OMSResponse>
{
    private readonly ICRMCaseWorkflowService _crmCaseWorkflowService;
    public UpdateCRMCaseWorkflowHandler(ICRMCaseWorkflowService crmCaseWorkflowService)
    {
        _crmCaseWorkflowService = crmCaseWorkflowService;
    }

    public async Task<OMSResponse> Handle(UpdateCRMCaseWorkflowCommand command, CancellationToken cancellationToken)
    {
        var CRMCaseWorkflow = await _crmCaseWorkflowService.GetCRMCaseWorkflowById(command.model.Id);
        if (CRMCaseWorkflow == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find crm case Workflow!");

        command.model.Created = CRMCaseWorkflow.Created;
        command.model.CreatedBy = CRMCaseWorkflow.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _crmCaseWorkflowService.UpdateCRMCaseWorkflow(command.model.Adapt<BuildingBlocks.Domain.Entities.CRMCaseWorkflow>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}