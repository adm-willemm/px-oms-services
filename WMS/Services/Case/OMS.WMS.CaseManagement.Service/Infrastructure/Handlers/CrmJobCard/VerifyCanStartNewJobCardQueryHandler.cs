using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmJobCard;

public class VerifyCanStartNewJobCardQueryHandler : IRequestHandler<VerifyCanStartNewJobCardQuery, OMSResponse>
{
    private readonly IJobCardService _JobCardService;

    public VerifyCanStartNewJobCardQueryHandler(IJobCardService JobCardService)
    {
        _JobCardService = JobCardService;
    }

    public async Task<OMSResponse> Handle(VerifyCanStartNewJobCardQuery query, CancellationToken cancellationToken)
    {
        var result = await _JobCardService.VerifyCanStartNewJobCardAsync(query.AssignedToFAId);
        return OMSResponse.CustomExistsResponse(result);
    }
}

