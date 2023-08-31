using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Retailer.Service.Query.Company;

namespace OMS.WMS.Retailer.Service.Handler.Companies;

public class GetCompanyTypesHandler : IRequestHandler<GetCompanyTypesQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public GetCompanyTypesHandler(ICompanyService companyService)
    {
        _companyService = companyService; 
    }
    public async Task<OMSResponse> Handle(GetCompanyTypesQuery request, CancellationToken cancellationToken)
    {
        var response = await _companyService.GetCompanyTypes();
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<CompanyTypeDto>>());
    }
}
