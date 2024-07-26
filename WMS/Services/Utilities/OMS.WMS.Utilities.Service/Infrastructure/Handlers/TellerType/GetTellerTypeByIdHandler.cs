using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetTellerTypeByIdHandler : IRequestHandler<GetTellerTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetTellerTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetTellerTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetTellerTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<TellerTypeDto>());
    }
}