using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllBusinessCategoryHandler : IRequestHandler<GetAllBusinessCategoryQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllBusinessCategoryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllBusinessCategoryQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllBusinessCategory();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<BusinessCategoryDto>>());
    }
}