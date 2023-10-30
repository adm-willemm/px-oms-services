using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;

namespace OMS.WMS.JobCardManagement.Service.Infrastructure.Handlers.CrmJobCard;

public class CreateJobCardCommandHandler : IRequestHandler<CreateJobCardCommand, OMSResponse>
{
    private readonly IJobCardService _jobCardService;

    public CreateJobCardCommandHandler(IJobCardService jobCardService)
    {
        _jobCardService = jobCardService;
    }

    public async Task<OMSResponse> Handle(CreateJobCardCommand command, CancellationToken cancellationToken)
    {
        var data = command.Model.Adapt<JobCard>();
        var operatingTime = command.Model.Adapt<JobCardOperatingTime>();
        data.JobCardOperatingTimes.Add(operatingTime);
        var operation = await _jobCardService.CreateJobCardAsync(data);
        return OMSResponse.CreateResponse(operation);
    }
}

