using BuildingBlocks.Domain.Models;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardActivityItemResponse;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.JobCardActivityItemResponse;

public class GetJobCardActivityItemResponsesByJobCardIdCommandHandler : IRequestHandler<GetJobCardActivityItemResponsesByJobCardIdQuery, OMSResponse>
{
    private readonly IJobCardActivityService _jobCardActivityService;

    public GetJobCardActivityItemResponsesByJobCardIdCommandHandler(IJobCardActivityService jobCardActivityService)
    {
        _jobCardActivityService = jobCardActivityService;
    }

    public async Task<OMSResponse> Handle(GetJobCardActivityItemResponsesByJobCardIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _jobCardActivityService.GetJobCardActivityItemResponsesByJobCardIdAsync(query.Id);
        return OMSResponse.CustomExistsResponse(data);
    }
}

