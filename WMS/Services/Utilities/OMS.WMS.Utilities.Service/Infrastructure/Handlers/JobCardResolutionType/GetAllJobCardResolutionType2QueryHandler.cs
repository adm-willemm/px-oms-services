using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllJobCardResolutionType2QueryHandler : IRequestHandler<GetAllJobCardResolutionType2Query, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllJobCardResolutionType2QueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllJobCardResolutionType2Query query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllJobCardResolutionType2s();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<JobCardResolutionType2Dto>>());
    }
}