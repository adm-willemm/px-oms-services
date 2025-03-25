using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetCommissionClassByIdHandler : IRequestHandler<GetCommissionClassByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetCommissionClassByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetCommissionClassByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetCommissionClassById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<CommissionClassDto>());
    }
}