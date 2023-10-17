using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.RetailerUtilities;

namespace OMS.WMS.Company.Service.Handler.RetailerUtilities;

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
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<List<FinancialClassDto>>());
    }
}