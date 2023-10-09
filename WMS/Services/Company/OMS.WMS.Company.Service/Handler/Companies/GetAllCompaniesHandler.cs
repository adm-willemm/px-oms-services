using OMS.WMS.Company.Data;
using OMS.WMS.Company.Data.Responses.Companies;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Company;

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
        return OMSResponse.CustomExistsResponse(new CompanyProfileListResponse { CompanyProfileResponse = response.Item1?.ToCompanyListResponse(), CurrentPage = request.Page, PageSize = request.PageSize,
         TotalPages = (int)Math.Ceiling(response.Item2 / (double)request.PageSize)});
    }
}