using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllCRMCaseTypeHandler : IRequestHandler<GetAllCRMCaseTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllCRMCaseTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllCRMCaseTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllCRMCaseType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<CRMCaseTypeDto>>());
    }
}