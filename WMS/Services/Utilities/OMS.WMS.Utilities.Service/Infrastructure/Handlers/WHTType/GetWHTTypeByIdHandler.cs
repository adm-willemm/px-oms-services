using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetWHTTypeByIdHandler : IRequestHandler<GetWHTTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetWHTTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetWHTTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetWHTTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<WHTTypeDto>());
    }
}