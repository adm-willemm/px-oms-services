using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.CompanyUtilities;

namespace OMS.WMS.Company.Service.Handler.CompanyUtilities;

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
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<List<DesignationDto>>());
    }
}