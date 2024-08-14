using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmJobCard;

public class GetJobCardAuditWithStatusChangesByIdCommandHandler : IRequestHandler<GetJobCardAuditWithStatusChangesByIdQuery, OMSResponse>
{
    private readonly IJobCardService _JobCardService;

    public GetJobCardAuditWithStatusChangesByIdCommandHandler(IJobCardService JobCardService)
    {
        _JobCardService = JobCardService;
    }

    public async Task<OMSResponse> Handle(GetJobCardAuditWithStatusChangesByIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _JobCardService.GetJobCardAuditWithStatusChangesByIdAsync(query.Id);
        return OMSResponse.CustomExistsResponse(data);
    }
}

