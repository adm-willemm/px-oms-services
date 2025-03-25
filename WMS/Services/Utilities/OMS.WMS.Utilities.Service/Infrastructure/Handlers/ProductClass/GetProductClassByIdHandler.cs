using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetProductClassByIdHandler : IRequestHandler<GetProductClassByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetProductClassByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetProductClassByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetProductClassById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<ProductClassDto>());
    }
}