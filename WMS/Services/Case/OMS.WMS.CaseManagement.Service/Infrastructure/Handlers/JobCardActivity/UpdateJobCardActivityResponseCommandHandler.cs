using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCardActivityResponse;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.JobCardActivityResponse;

public class UpdateJobCardActivityResponseCommandHandler : IRequestHandler<UpdateJobCardActivityResponseCommand, OMSResponse>
{
    private readonly IJobCardActivityService _jobCardActivityService;

    public UpdateJobCardActivityResponseCommandHandler(IJobCardActivityService jobCardActivityService)
    {
        _jobCardActivityService = jobCardActivityService;
    }

    public async Task<OMSResponse> Handle(UpdateJobCardActivityResponseCommand command, CancellationToken cancellationToken)
    {

        var jobCardActivityResponse = await _jobCardActivityService.VerifyJobCardActivityResponseExistsAsync(command.model.JobCardId, command.model.JobCardActivityId);

        if (jobCardActivityResponse == false)
            return OMSResponse.RecordExistsConflictResponse(jobCardActivityResponse, "Job Card Activity Response does not exists!");

        command.model.Modified = DateTimeOffset.Now;

        if (command.model.IsNotNull())
        {
            command.model.Modified = DateTimeOffset.Now;

            var result = await _jobCardActivityService.UpdateJobCardActivityResponsesAsync(command.model);
            return OMSResponse.CustomResponse(result);
        }
        return OMSResponse.CustomResponse(false);
    }
}

