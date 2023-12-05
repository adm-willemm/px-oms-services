
namespace OMS.WMS.Company.Service.Handler.BankDetail;

using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Query.BankDetail;

public class GetAllBanksHandler : IRequestHandler<GetAllBanksQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetAllBanksHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }
    public async Task<OMSResponse> Handle(GetAllBanksQuery query, CancellationToken token = default)
    {
        var response = await _companyService.GetAllBanks(query.pagination, query.Filter, token);
        var data = response.EntityData?.Adapt<List<BuildingBlocks.Domain.Models.BankDto>>();

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Banks = data,
                        CurrentPage = query.pagination.Page,
                        PageSize = query.pagination.PageSize,
                        OrderBy = query.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(response.TotalCount / (double)query.pagination.PageSize)
                    });
    }
}