using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllCRMCaseRequestTypeHandler : IRequestHandler<GetAllCRMCaseRequestTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllCRMCaseRequestTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllCRMCaseRequestTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllCRMCaseRequestType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<CRMCaseRequestTypeDto>>());
    }
}