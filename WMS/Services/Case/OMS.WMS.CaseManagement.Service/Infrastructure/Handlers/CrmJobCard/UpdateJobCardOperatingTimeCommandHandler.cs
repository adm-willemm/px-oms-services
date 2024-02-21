using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmJobCard;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

public class UpdateJobCardOperatingTimeCommandHandler : IRequestHandler<UpdateJobCardOperatingTimeCommand, OMSResponse>
{
    private readonly IJobCardService _jobCardService;

    public UpdateJobCardOperatingTimeCommandHandler(IJobCardService jobCardService)
    {
        _jobCardService = jobCardService;
    }

    public async Task<OMSResponse> Handle(UpdateJobCardOperatingTimeCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var existingJobCardOperatingTime = await _jobCardService.GetJobCardOperatingTimeByIdAsync(command.Model.Id.Value);

        if (existingJobCardOperatingTime.IsNotNull())
        {
            var data = existingJobCardOperatingTime;

            var mappedJobCardOperatingTime = command.Model.Adapt(data);

            operation = await _jobCardService.UpdateJobCardOperatingTimeAsync(mappedJobCardOperatingTime);
        }
        return OMSResponse.UpdateResponse(operation);
    }
}

