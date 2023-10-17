using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.CompanyUtilities;

namespace OMS.WMS.Company.Service.Handler.CompanyUtilities;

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
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<List<TitleDto>>());
    }
}