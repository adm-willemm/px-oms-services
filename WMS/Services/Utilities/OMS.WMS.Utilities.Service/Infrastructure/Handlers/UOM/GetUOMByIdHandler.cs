using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetUOMByIdHandler : IRequestHandler<GetUOMByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetUOMByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetUOMByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetUOMById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<UOMDto>());
    }
}