using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Retailer.Service.Query.Company;

namespace OMS.WMS.Retailer.Service.Handler.Company;

public class GetAllCompaniesHandler : IRequestHandler<GetAllCompaniesQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public GetAllCompaniesHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetAllCompaniesQuery request, CancellationToken cancellationToken)
    {
        var response = await _companyService.GetAllCompanies(request.Page, request.PageSize, request.Filter);
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<CompanyDto>>());
    }
}