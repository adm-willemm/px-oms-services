using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetRetailerTypeByIdHandler : IRequestHandler<GetRetailerTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetRetailerTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetRetailerTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetRetailerTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<RetailerTypeDto>());
    }
}