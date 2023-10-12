using OMS.WMS.CaseManagement.Service.Infrastructure.Commands.JobCard;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmJobCard;

public class DeleteJobCardCommandHandler : IRequestHandler<DeleteJobCardCommand, OMSResponse>
{
    private readonly IJobCardService _JobCardService;

    public DeleteJobCardCommandHandler(IJobCardService JobCardService)
    {
        _JobCardService = JobCardService;
    }

    public async Task<OMSResponse> Handle(DeleteJobCardCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var existingJobCard = context.Items["jobCard"];

        if (existingJobCard.IsNotNull())
        {
            var crmJobCard = (JobCard)existingJobCard;
            crmJobCard.IsDeleted = true;
            crmJobCard.IsActive = false;
            operation = await _JobCardService.DeleteJobCardAsync(crmJobCard);
        }
        return OMSResponse.DeleteResponse(operation);
    }
}

