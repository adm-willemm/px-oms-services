using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.CompanyUtilities;

namespace OMS.WMS.Company.Service.Handler.CompanyUtilities;

public class GetGenderHandler : IRequestHandler<GetGenderQuery, OMSResponse>
{
    private readonly ICompanyUtilityService _companyUtilityService;
    public GetGenderHandler(ICompanyUtilityService companyUtilityService)
    {
        _companyUtilityService = companyUtilityService;
    }

    public async Task<OMSResponse> Handle(GetGenderQuery request, CancellationToken cancellationToken)
    {
        var response = await _companyUtilityService.GetGender();
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<List<GenderDto>>());
    }
}