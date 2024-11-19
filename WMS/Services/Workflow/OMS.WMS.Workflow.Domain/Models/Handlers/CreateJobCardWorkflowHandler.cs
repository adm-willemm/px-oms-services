using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using MediatR;
using OMS.WMS.Workflow.Service.Command.JobCardWorkflow;
using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Workflow.Domain.Services;
using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.Workflow.Service.Handler.JobCardWorkflow;

public class CreateJobCardWorkflowHandler : IRequestHandler<CreateJobCardWorkflowCommand, OMSResponse>
{
    private readonly IJobCardWorkflowService _jobCardWorkflowService;
    public CreateJobCardWorkflowHandler(IJobCardWorkflowService jobCardWorkflowService)
    {
        _jobCardWorkflowService = jobCardWorkflowService;
    }

    public async Task<OMSResponse> Handle(CreateJobCardWorkflowCommand command, CancellationToken cancellationToken)
    {
        command.model.IsActive = true;

        var instance = await _jobCardWorkflowService.AddJobCardWorkflow(command.model.Adapt<BuildingBlocks.Domain.Entities.JobCardWorkflow>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance);

        return OMSResponse.CustomResponse(false);
    }
}