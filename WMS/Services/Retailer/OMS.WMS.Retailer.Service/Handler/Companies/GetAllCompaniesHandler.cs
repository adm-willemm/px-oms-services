using OMS.WMS.Retailer.Data;
using OMS.WMS.Retailer.Data.Responses.Companies;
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
       var result = new PagedList<CompanyProfileResponse>(response.Item1?.ToCompanyListResponse(), request.Page, request.PageSize, response.Item2);
        return OMSResponse.CustomExistsResponse(result);
    }
}