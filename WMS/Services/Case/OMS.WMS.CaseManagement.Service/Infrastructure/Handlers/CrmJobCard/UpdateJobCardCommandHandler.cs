using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmJobCard;
using BuildingBlocks.Domain.Entities;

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

        if (existingJobCard.IsNotNull())
        {
            var mappedJobCard = command.Model.Adapt((JobCard)existingJobCard);

            operation = await _jobCardService.UpdateJobCardAsync(mappedJobCard);
        }
        return OMSResponse.UpdateResponse(operation);
    }
}

