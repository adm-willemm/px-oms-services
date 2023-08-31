using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Retailer.Service.Query.CompanyUtilities;

namespace OMS.WMS.Retailer.Service.Handler.CompanyUtilities;

public class GetDesignationHandler : IRequestHandler<GetDesignationQuery, OMSResponse>
{
    private readonly ICompanyUtilityService _companyUtilityService;
    public GetDesignationHandler(ICompanyUtilityService companyUtilityService)
    {
        _companyUtilityService = companyUtilityService;
    }

    public async Task<OMSResponse> Handle(GetDesignationQuery request, CancellationToken cancellationToken)
    {
        var response = await _companyUtilityService.GetDesignation();
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<DesignationDto>>());
    }
}