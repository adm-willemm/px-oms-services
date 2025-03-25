using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllCRMCaseResolutionTypeHandler : IRequestHandler<GetAllCRMCaseResolutionTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllCRMCaseResolutionTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllCRMCaseResolutionTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllCRMCaseResolutionType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<CRMCaseResolutionTypeDto>>());
    }
}