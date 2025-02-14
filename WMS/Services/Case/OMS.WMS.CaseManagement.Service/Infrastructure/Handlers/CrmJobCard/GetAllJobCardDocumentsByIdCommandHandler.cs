using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmJobCard;

public class GetAllJobCardDocumentsByIdCommandHandler : IRequestHandler<GetAllJobCardDocumentsByIdQuery, OMSResponse>
{
    private readonly IJobCardService _JobCardService;

    public GetAllJobCardDocumentsByIdCommandHandler(IJobCardService JobCardService)
    {
        _JobCardService = JobCardService;
    }

    public async Task<OMSResponse> Handle(GetAllJobCardDocumentsByIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _JobCardService.GetAllJobCardDocumentsById(query.Id);
        return OMSResponse.CustomExistsResponse(data);
    }
}

