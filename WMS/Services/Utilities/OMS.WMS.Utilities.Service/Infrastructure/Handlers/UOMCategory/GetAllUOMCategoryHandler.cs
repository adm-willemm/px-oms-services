using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllUOMCategoryHandler : IRequestHandler<GetAllUOMCategoryQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllUOMCategoryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllUOMCategoryQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllUOMCategory();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<UOMCategoryDto>>());
    }
}