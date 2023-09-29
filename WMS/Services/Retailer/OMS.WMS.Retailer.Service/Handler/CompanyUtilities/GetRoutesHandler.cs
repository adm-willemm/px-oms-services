using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Retailer.Service.Query.CompanyUtilities;

namespace OMS.WMS.Retailer.Service.Handler.CompanyUtilities;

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
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<RouteDto>>());
    }
}
