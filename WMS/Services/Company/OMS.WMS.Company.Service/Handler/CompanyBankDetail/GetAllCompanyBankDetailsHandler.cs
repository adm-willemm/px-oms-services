using Azure.Core;
using Azure;
using Mapster;
using OMS.WMS.Company.Service.Query.BankDetail;

namespace OMS.WMS.Company.Service.Handler.BankDetail;

public class GetAllCompanyBankDetailsHandler : IRequestHandler<GetAllCompanyBankDetailsQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetAllCompanyBankDetailsHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetAllCompanyBankDetailsQuery query, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetAllCompanyBanksDetails(query.pagination, query.Filter);
        var data = result.EntityData;
        return OMSResponse.CustomExistsResponse(
                   new
                   {
                       Data = data,
                       CurrentPage = query.pagination.Page,
                       PageSize = query.pagination.PageSize,
                       OrderBy = query.pagination.SortBy,
                       TotalPages = (int)Math.Ceiling(result.TotalCount / (double)query.pagination.PageSize)
                   });
    }
}