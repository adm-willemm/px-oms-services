using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllCommissionClassHandler : IRequestHandler<GetAllCommissionClassQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllCommissionClassHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllCommissionClassQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllCommissionClass();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<CommissionClassDto>>());
    }
}