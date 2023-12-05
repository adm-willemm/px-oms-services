using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmJobCard;

public class GetJobCardByIdCommandHandler : IRequestHandler<GetJobCardByIdQuery, OMSResponse>
{
    private readonly IJobCardService _JobCardService;

    public GetJobCardByIdCommandHandler(IJobCardService JobCardService)
    {
        _JobCardService = JobCardService;
    }

    public async Task<OMSResponse> Handle(GetJobCardByIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _JobCardService.GetJobCardByIdAsync(query.JobCardId);
        var mappedData = data?.Adapt<JobCardOutputModel>();
        return OMSResponse.CustomExistsResponse(mappedData);
    }
}

