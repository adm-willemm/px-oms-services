using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Retailer.Service.Query.CompanyUtilities;

namespace OMS.WMS.Retailer.Service.Handler.CompanyUtilities;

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
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<GenderDto>>());
    }
}