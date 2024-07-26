using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetWHTClassByIdHandler : IRequestHandler<GetWHTClassByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetWHTClassByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetWHTClassByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetWHTClassById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<WHTClassDto>());
    }
}