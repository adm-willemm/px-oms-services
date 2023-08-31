using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Retailer.Service.Query.RetailerUtilities;

namespace OMS.WMS.Retailer.Service.Handler.RetailerUtilities;

public class GetFinancialClassesHandler : IRequestHandler<GetFinancialClassesQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _retailerUtilityService;
    public GetFinancialClassesHandler(IRetailerUtilityService retailerUtilityService)
    {
        _retailerUtilityService = retailerUtilityService;
    }

    public async Task<OMSResponse> Handle(GetFinancialClassesQuery request, CancellationToken cancellationToken)
    {
        var response = await _retailerUtilityService.GetFinancialClasses();
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<FinancialClassDto>>());
    }
}