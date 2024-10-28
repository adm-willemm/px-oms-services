using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmJobCard;

public class GetTotalAssignedJobCardsToFAByIdQueryHandler : IRequestHandler<GetTotalAssignedJobCardsToFAByIdQuery, OMSResponse>
{
    private readonly IJobCardService _JobCardService;

    public GetTotalAssignedJobCardsToFAByIdQueryHandler(IJobCardService JobCardService)
    {
        _JobCardService = JobCardService;
    }

    public async Task<OMSResponse> Handle(GetTotalAssignedJobCardsToFAByIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _JobCardService.GetTotalAssignedJobCardsToFAByIdAsync(query.assignedToFAId);
        return OMSResponse.CustomExistsResponse(data);
    }
}

