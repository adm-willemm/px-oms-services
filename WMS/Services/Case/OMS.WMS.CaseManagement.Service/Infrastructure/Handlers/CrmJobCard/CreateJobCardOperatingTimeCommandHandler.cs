using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;

namespace OMS.WMS.JobCardManagement.Service.Infrastructure.Handlers.CrmJobCard;

public class CreateJobCardOperatingTimeCommandHandler : IRequestHandler<CreateJobCardOperatingTimeCommand, OMSResponse>
{
    private readonly IJobCardService _jobCardService;

    public CreateJobCardOperatingTimeCommandHandler(IJobCardService jobCardService)
    {
        _jobCardService = jobCardService;
    }

    public async Task<OMSResponse> Handle(CreateJobCardOperatingTimeCommand command, CancellationToken cancellationToken)
    {
        var data = command.Model.Adapt<JobCardOperatingTime>();
        var operation = await _jobCardService.CreateJobCardOperatingTimeAsync(data, command.Model.CreatedBy);
        return OMSResponse.CreateResponse(operation);
    }
}

