using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmJobCard;

public class GetJobCardStatusChangesByIdCommandHandler : IRequestHandler<GetJobCardStatusChangesByIdQuery, OMSResponse>
{
    private readonly IJobCardService _JobCardService;

    public GetJobCardStatusChangesByIdCommandHandler(IJobCardService JobCardService)
    {
        _JobCardService = JobCardService;
    }

    public async Task<OMSResponse> Handle(GetJobCardStatusChangesByIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _JobCardService.GetJobCardStatusChangesByIdAsync(query.Id);
        return OMSResponse.CustomExistsResponse(data);
    }
}

