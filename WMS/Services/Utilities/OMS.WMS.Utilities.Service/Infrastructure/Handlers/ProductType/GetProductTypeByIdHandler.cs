using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetProductTypeByIdHandler : IRequestHandler<GetProductTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetProductTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetProductTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetProductTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<ProductTypeDto>());
    }
}