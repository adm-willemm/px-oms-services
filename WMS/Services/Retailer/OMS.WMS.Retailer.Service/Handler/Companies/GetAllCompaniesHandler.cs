using BuildingBlocks.Domain;
using Mapster;
using OMS.WMS.Retailer.Service.Query.Company;

namespace OMS.WMS.Retailer.Service.Handler.Company;

public class GetAllCompaniesHandler : IRequestHandler<GetAllCompaniesQuery, BaseApiResponse<IEnumerable<CompanyDto>>>
{
    private readonly ICompanyService _companyService;
    public GetAllCompaniesHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<BaseApiResponse<IEnumerable<CompanyDto>>> Handle(GetAllCompaniesQuery request, CancellationToken cancellationToken)
    {
        var response = await _companyService.GetAllCompanies();
        if(response?.Count() < 1)
            return BaseApiResponse<IEnumerable<CompanyDto>>.ErrorResponse(CompanyServiceCustomMessages.CompanyNotFound);

        return BaseApiResponse<IEnumerable<CompanyDto>>.SuccessResponse(response.Adapt<IEnumerable<CompanyDto>>());
    }
}