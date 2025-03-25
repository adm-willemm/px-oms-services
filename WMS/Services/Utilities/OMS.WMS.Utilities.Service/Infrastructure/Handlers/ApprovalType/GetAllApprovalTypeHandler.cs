using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllApprovalTypeHandler : IRequestHandler<GetAllApprovalTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllApprovalTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllApprovalTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllApprovalType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<ApprovalTypeDto>>());
    }
}