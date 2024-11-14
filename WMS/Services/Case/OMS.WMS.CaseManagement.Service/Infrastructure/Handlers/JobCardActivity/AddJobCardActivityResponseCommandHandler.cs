using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Entities;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.DailyStartEndTime;
using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCardActivityResponse;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.DailyStartEndTime;

public class AddJobCardActivityResponseCommandHandler : IRequestHandler<AddJobCardActivityResponseCommand, OMSResponse>
{
    private readonly IJobCardActivityService _jobCardActivityService;
    public AddJobCardActivityResponseCommandHandler(IJobCardActivityService jobCardActivityService)
    {
        _jobCardActivityService = jobCardActivityService;
    }

    public async Task<OMSResponse> Handle(AddJobCardActivityResponseCommand command, CancellationToken cancellationToken)
    {
        var jobCardActivityResponse = await _jobCardActivityService.VerifyJobCardActivityResponseExistsAsync(command.model.JobCardId, command.model.JobCardActivityId);

        if (jobCardActivityResponse)
            return OMSResponse.RecordExistsConflictResponse(jobCardActivityResponse, "Job Card Activity already exists!");


        command.model.Created = DateTimeOffset.Now;
        command.model.Modified = DateTimeOffset.Now;

        var response = await _jobCardActivityService.CreateJobCardActivityResponsesAsync(command.model);
        return OMSResponse.SuccessResponse(response);
    }
}

