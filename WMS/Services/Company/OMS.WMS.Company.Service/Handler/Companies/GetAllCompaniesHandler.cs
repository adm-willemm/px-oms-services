
namespace OMS.WMS.Company.Service.Handler.Company;

using BuildingBlocks.Domain.Models;
using Mapster;

public class GetAllCompaniesHandler : IRequestHandler<Query.Company.GetAllCompaniesQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetAllCompaniesHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }
    public async Task<OMSResponse> Handle(Query.Company.GetAllCompaniesQuery query, CancellationToken token = default)
    {
        var response = await _companyService.GetAllCompanies(query.pagination, query.Filter, token);
        var data = response.EntityData?.Adapt<List<BuildingBlocks.Domain.Models.CompanyDto>>();

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Companies = response.EntityData,
                        CurrentPage = query.pagination.Page,
                        PageSize = query.pagination.PageSize,
                        OrderBy = query.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(response.TotalCount / (double)query.pagination.PageSize)
                    });
    }
}