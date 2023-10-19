
namespace OMS.WMS.Company.Service.Handler.Company;

using Mapster;
using BuildingBlocks.Domain.Models;

//using Data;
using Data.Responses.Companies;
using Query.Company;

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
        var data = response.Item1?.Adapt<List<CompanyProfileResponse>>();

        return OMSResponse.CustomExistsResponse(
                    new CompanyProfileListResponse
                        {
                            CompanyProfileResponse = data,
                            CurrentPage = request.Page,
                            PageSize = request.PageSize,
                            TotalPages = (int)Math.Ceiling(response.Item2 / (double)request.PageSize)
                        });
       
    }
}