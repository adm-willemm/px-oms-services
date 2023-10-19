
namespace OMS.WMS.Company.Service.Handler.Company;

using Mapster;

public class GetAllCompaniesHandler : IRequestHandler<Query.Company.GetAllCompaniesQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetAllCompaniesHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(Query.Company.GetAllCompaniesQuery query, CancellationToken cancellationToken)
    {
        var response = await _companyService.GetAllCompanies(query.Page, query.PageSize, query.Filter);
        var data = response.Item1?.Adapt<List<BuildingBlocks.Domain.Models.CompanyDto>>();

        return OMSResponse.CustomExistsResponse(
                    new
                        {
                            Companies = data,
                            CurrentPage = query.Page,
                            PageSize = query.PageSize,
                            TotalPages = (int)Math.Ceiling(response.Item2 / (double)query.PageSize)
                        });
    }
}