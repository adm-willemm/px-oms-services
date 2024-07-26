using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetITCRiskTypeByIdHandler : IRequestHandler<GetITCRiskTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetITCRiskTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetITCRiskTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetITCRiskTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<ITCRiskTypeDto>());
    }
}