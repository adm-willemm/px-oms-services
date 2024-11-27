using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllJobCardResolutionType3QueryHandler : IRequestHandler<GetAllJobCardResolutionType3Query, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllJobCardResolutionType3QueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllJobCardResolutionType3Query query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllJobCardResolutionType3s();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<JobCardResolutionType3Dto>>());
    }
}