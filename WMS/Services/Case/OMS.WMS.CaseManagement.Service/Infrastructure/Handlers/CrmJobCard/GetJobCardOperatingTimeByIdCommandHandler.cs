using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmJobCard;

public class GetJobCardOperatingTimeByIdCommandHandler : IRequestHandler<GetJobCardOperatingTimeByIdQuery, OMSResponse>
{
    private readonly IJobCardService _JobCardService;

    public GetJobCardOperatingTimeByIdCommandHandler(IJobCardService JobCardService)
    {
        _JobCardService = JobCardService;
    }

    public async Task<OMSResponse> Handle(GetJobCardOperatingTimeByIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _JobCardService.GetJobCardOperatingTimeByIdAsync(query.Id);
        return OMSResponse.CustomExistsResponse(data);
    }
}

