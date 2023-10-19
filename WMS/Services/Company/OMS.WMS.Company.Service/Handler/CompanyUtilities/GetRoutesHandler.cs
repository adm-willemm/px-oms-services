using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.CompanyUtilities;

namespace OMS.WMS.Company.Service.Handler.CompanyUtilities;

public class GetRoutesHandler : IRequestHandler<GetRoutesQuery, OMSResponse>
{
    private readonly ICompanyUtilityService _companyUtilityService;
    public GetRoutesHandler(ICompanyUtilityService companyUtilityService)
    {
        _companyUtilityService = companyUtilityService;
    }

    public async Task<OMSResponse> Handle(GetRoutesQuery request, CancellationToken cancellationToken)
    {
        var response = await _companyUtilityService.GetRoutes();
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<List<RouteDto>>());
    }
}
