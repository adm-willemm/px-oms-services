using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllJobCardResolutionType1QueryHandler : IRequestHandler<GetAllJobCardResolutionType1Query, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllJobCardResolutionType1QueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllJobCardResolutionType1Query query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllJobCardResolutionType1s();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<JobCardResolutionType1Dto>>());
    }
}