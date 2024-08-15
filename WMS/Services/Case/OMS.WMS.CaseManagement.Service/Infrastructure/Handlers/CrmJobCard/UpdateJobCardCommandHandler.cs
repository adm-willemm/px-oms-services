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

        var existingJobCard = await _jobCardService.GetJobCardByIdAsync(command.Model.JobCardId);
        int newStatusId = command.Model.CurrentStatusId;
        var newAssignedFA = command.Model.AssignedToId;
        var oldAssignedFA = (existingJobCard != null)? existingJobCard.AssignedToId : null;

        if (existingJobCard.IsNotNull())
        {
            var created = existingJobCard.Created;
            var createdBy = existingJobCard.CreatedBy;

            var data = existingJobCard;
            int oldStatusId = data.CurrentStatusId;
            var mappedJobCard = command.Model.Adapt(data);

            mappedJobCard.Created = created;
            mappedJobCard.CreatedBy = createdBy;
            mappedJobCard.ModifiedBy = command.Model.ModifiedBy;
            mappedJobCard.Modified = DateTimeOffset.Now;

            if (newStatusId != oldStatusId)
            {
                var statusChange = new JobCardStatusChange
                {
                    IsActive = true,
                    JobCardId = mappedJobCard.Id,
                    JobCardStatusId = mappedJobCard.CurrentStatusId,
                    SortId = 1,
                    Created = DateTimeOffset.Now,
                    CreatedBy = command.Model.ModifiedBy,
                    Modified = DateTimeOffset.Now,
                    ModifiedBy = command.Model.ModifiedBy,
                };

                var operatingTime = command.Model.JobCardOperatingTime.Adapt<JobCardOperatingTime>();
                if (operatingTime != null)
                {
                    mappedJobCard.JobCardOperatingTimes.Add(operatingTime);
                }
                mappedJobCard.JobCardStatusChanges.Add(statusChange);
            }
            else
            {
                if (newAssignedFA != oldAssignedFA)
                {
                    if (newAssignedFA != null)
                    {
                        var statusChange = new JobCardStatusChange
                        {
                            IsActive = true,
                            JobCardId = mappedJobCard.Id,
                            JobCardStatusId = (int)JobCardStatusEnum.ReAssigned,
                            SortId = 1,
                            Created = DateTimeOffset.Now,
                            CreatedBy = command.Model.ModifiedBy,
                            Modified = DateTimeOffset.Now,
                            ModifiedBy = command.Model.ModifiedBy,
                        };

                        var operatingTime = command.Model.JobCardOperatingTime.Adapt<JobCardOperatingTime>();
                        if (operatingTime != null)
                        {
                            mappedJobCard.JobCardOperatingTimes.Add(operatingTime);
                        }
                        
                        mappedJobCard.JobCardStatusChanges.Add(statusChange);
                        mappedJobCard.CurrentStatusId = (int)JobCardStatusEnum.ReAssigned;
                    }
                }
            }

            operation = await _jobCardService.UpdateJobCardAsync(mappedJobCard);
        }
        return OMSResponse.UpdateResponse(operation);
    }
}

