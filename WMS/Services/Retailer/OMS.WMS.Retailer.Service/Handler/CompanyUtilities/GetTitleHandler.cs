using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Retailer.Service.Query.CompanyUtilities;

namespace OMS.WMS.Retailer.Service.Handler.CompanyUtilities;

public class GetTitleHandler : IRequestHandler<GetTitleQuery, OMSResponse>
{
    private readonly ICompanyUtilityService _companyUtilityService;
    public GetTitleHandler(ICompanyUtilityService companyUtilityService)
    {
        _companyUtilityService = companyUtilityService;
    }

    public async Task<OMSResponse> Handle(GetTitleQuery request, CancellationToken cancellationToken)
    {
        var response = await _companyUtilityService.GetTitle();
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<TitleDto>>());
    }
}