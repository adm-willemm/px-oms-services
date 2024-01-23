using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.RetailerUtilities;

namespace OMS.WMS.Company.Service.Handler.RetailerUtilities;

public class GetCommissionClassesHandler : IRequestHandler<GetCommissionClassesQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _retailerUtilityService;
    public GetCommissionClassesHandler(IRetailerUtilityService retailerUtilityService)
    {
        _retailerUtilityService = retailerUtilityService;
    }

    public async Task<OMSResponse> Handle(GetCommissionClassesQuery query, CancellationToken cancellationToken)
    {
        var response = await _retailerUtilityService.GetCommissionClasses();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<CommissionClassDto>>());
    }
}