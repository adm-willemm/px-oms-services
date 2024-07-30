using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllCRMCaseProblemTypeHandler : IRequestHandler<GetAllCRMCaseProblemTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllCRMCaseProblemTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllCRMCaseProblemTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllCRMCaseProblemType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<CRMCaseProblemTypeDto>>());
    }
}