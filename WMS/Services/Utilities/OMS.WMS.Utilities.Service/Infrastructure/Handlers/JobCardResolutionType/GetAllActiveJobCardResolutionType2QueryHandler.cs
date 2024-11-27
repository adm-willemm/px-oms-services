using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllActiveJobCardResolutionType2QueryHandler : IRequestHandler<GetAllActiveJobCardResolutionType2Query, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllActiveJobCardResolutionType2QueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllActiveJobCardResolutionType2Query query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllActiveJobCardResolutionType2s();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<JobCardResolutionType2Dto>>());
    }
}