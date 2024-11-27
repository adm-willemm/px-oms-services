using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllActiveJobCardResolutionType3QueryHandler : IRequestHandler<GetAllActiveJobCardResolutionType3Query, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllActiveJobCardResolutionType3QueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllActiveJobCardResolutionType3Query query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllActiveJobCardResolutionType3s();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<JobCardResolutionType3Dto>>());
    }
}