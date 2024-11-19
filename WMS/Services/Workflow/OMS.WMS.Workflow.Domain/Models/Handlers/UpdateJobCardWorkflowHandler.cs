using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Workflow.Domain.Services;
using OMS.WMS.Workflow.Service.Command.JobCardWorkflow;

namespace OMS.WMS.Workflow.Service.Handler.JobCardWorkflow;

public class UpdateJobCardWorkflowHandler : IRequestHandler<UpdateJobCardWorkflowCommand, OMSResponse>
{
    private readonly IJobCardWorkflowService _jobCardWorkflowService;
    public UpdateJobCardWorkflowHandler(IJobCardWorkflowService jobCardWorkflowService)
    {
        _jobCardWorkflowService = jobCardWorkflowService;
    }

    public async Task<OMSResponse> Handle(UpdateJobCardWorkflowCommand command, CancellationToken cancellationToken)
    {
        var JobCardWorkflow = await _jobCardWorkflowService.GetJobCardWorkflowById(command.model.Id);
        if (JobCardWorkflow == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find job card Workflow!");

        command.model.Created = JobCardWorkflow.Created;
        command.model.CreatedBy = JobCardWorkflow.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _jobCardWorkflowService.UpdateJobCardWorkflow(command.model.Adapt<BuildingBlocks.Domain.Entities.JobCardWorkflow>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}