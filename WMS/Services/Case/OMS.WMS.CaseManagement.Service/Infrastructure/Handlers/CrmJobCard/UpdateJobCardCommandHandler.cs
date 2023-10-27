using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmJobCard;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

public class UpdateJobCardCommandHandler : IRequestHandler<UpdateJobCardCommand, OMSResponse>
{
    private readonly IJobCardService _jobCardService;

    public UpdateJobCardCommandHandler(IJobCardService jobCardService)
    {
        _jobCardService = jobCardService;
    }

    public async Task<OMSResponse> Handle(UpdateJobCardCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var existingJobCard = context.Items["jobCard"];
        int newStatusId = command.Model.CurrentStatusId;

        if (existingJobCard.IsNotNull())
        {
            var data = (JobCard)existingJobCard;
            int oldStatusId = data.CurrentStatusId;
            var mappedJobCard = command.Model.Adapt(data);

            mappedJobCard.JobCardStatusChanges = new List<JobCardStatusChange>();
            mappedJobCard.JobCardType = null;
            mappedJobCard.JobCardCaseDetail = null;
            mappedJobCard.CRMCase = null;
            mappedJobCard.JobCardOperatingTimes = new List<JobCardOperatingTime>();

            if (newStatusId !=oldStatusId)
            {
                var statusChange = new JobCardStatusChange
                {
                    IsActive = true,
                    JobCardId = mappedJobCard.Id,
                    JobCardStatusId = mappedJobCard.CurrentStatusId,
                    CreatedBy = command.Model.ActionBy,
                    Created = command.Model.ActionDate,
                };

                var operatingTime = command.Model.JobCardOperatingTime.Adapt<JobCardOperatingTime>();

                mappedJobCard.JobCardStatusChanges.Add(statusChange);
                mappedJobCard.JobCardOperatingTimes.Add(operatingTime);
            }

            operation = await _jobCardService.UpdateJobCardAsync(mappedJobCard);
        }
        return OMSResponse.UpdateResponse(operation);
    }
}

