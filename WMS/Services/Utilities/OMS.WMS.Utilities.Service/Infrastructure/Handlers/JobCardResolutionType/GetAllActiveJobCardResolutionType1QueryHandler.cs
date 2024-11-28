using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllActiveJobCardResolutionType1QueryHandler : IRequestHandler<GetAllActiveJobCardResolutionType1Query, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllActiveJobCardResolutionType1QueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllActiveJobCardResolutionType1Query query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllActiveJobCardResolutionType1s();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<JobCardResolutionType1Dto>>());
    }
}