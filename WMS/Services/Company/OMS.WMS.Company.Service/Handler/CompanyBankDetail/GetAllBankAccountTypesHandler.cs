using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.BankDetail;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.BankDetail;

public class GetAllBankAccountTypesHandler : IRequestHandler<GetAllBankAccountTypesQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetAllBankAccountTypesHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetAllBankAccountTypesQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _companyService.GetAllBankAccountTypes(), "Bank Account Types record/s found!");
    }
}