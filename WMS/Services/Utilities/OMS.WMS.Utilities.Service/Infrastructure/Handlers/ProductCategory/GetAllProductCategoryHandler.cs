using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllProductCategoryHandler : IRequestHandler<GetAllProductCategoryQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllProductCategoryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllProductCategoryQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllProductCategory();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<ProductCategoryDto>>());
    }
}