
namespace OMS.WMS.Company.Service.Handler.Company;

using BuildingBlocks.Domain.Models;
using Mapster;

public class GetAllCompanyDocumentsHandler : IRequestHandler<Query.Company.GetAllCompanyDocumentsQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetAllCompanyDocumentsHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }
    public async Task<OMSResponse> Handle(Query.Company.GetAllCompanyDocumentsQuery query, CancellationToken token = default)
    {
        var response = await _companyService.GetAllCompanyDocuments(query.pagination, query.Filter, token);
        //var data = response.EntityData?.Adapt<List<BuildingBlocks.Domain.Models.CompanyDocumentDto>>();

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Data = response.EntityData,
                        CurrentPage = query.pagination.Page,
                        PageSize = query.pagination.PageSize,
                        OrderBy = query.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(response.TotalCount / (double)query.pagination.PageSize)
                    });
    }
}