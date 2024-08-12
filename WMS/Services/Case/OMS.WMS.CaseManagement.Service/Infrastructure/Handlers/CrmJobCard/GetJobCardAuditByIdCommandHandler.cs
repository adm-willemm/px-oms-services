using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmJobCard;

public class GetJobCardAuditByIdCommandHandler : IRequestHandler<GetJobCardAuditByIdQuery, OMSResponse>
{
    private readonly IJobCardService _JobCardService;

    public GetJobCardAuditByIdCommandHandler(IJobCardService JobCardService)
    {
        _JobCardService = JobCardService;
    }

    public async Task<OMSResponse> Handle(GetJobCardAuditByIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _JobCardService.GetJobCardAuditByIdAsync(query.Id);
        return OMSResponse.CustomExistsResponse(data);
    }
}

