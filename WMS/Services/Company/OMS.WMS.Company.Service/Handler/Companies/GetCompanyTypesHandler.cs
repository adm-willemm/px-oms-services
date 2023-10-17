using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetCompanyTypesHandler : IRequestHandler<GetCompanyTypesQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public GetCompanyTypesHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }
    public async Task<OMSResponse> Handle(GetCompanyTypesQuery request, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetCompanyTypes();
        if (result?.Count() < 1)
            return OMSResponse.CustomExistsResponse(result);

        return OMSResponse.SuccessResponse(JsonConverterExtension.ReformedJson(result).Adapt<List<CompanyTypeDto>>());
    }
}
