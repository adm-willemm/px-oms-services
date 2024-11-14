using BuildingBlocks.Domain.Models;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.JobCardActivity;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.JobCardActivity;

public class GetJobCardActivityByJobCardTypeIdCommandHandler : IRequestHandler<GetJobCardActivityByJobCardTypeIdQuery, OMSResponse>
{
    private readonly IJobCardActivityService _jobCardActivityService;

    public GetJobCardActivityByJobCardTypeIdCommandHandler(IJobCardActivityService jobCardActivityService)
    {
        _jobCardActivityService = jobCardActivityService;
    }

    public async Task<OMSResponse> Handle(GetJobCardActivityByJobCardTypeIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _jobCardActivityService.GetJobCardActivityByJobCardTypeIdAsync(query.Id);
        return OMSResponse.CustomExistsResponse(data);
    }
}

