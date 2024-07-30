using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllJobCardTypeHandler : IRequestHandler<GetAllJobCardTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllJobCardTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllJobCardTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllJobCardType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<JobCardTypeDto>>());
    }
}