using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.BankDetail;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.BankDetail;

public class GetAllBankBranchesByBankIdHandler : IRequestHandler<GetAllBankBranchesByBankIdQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetAllBankBranchesByBankIdHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetAllBankBranchesByBankIdQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _companyService.GetBankBranchesByBankId(query.BankId), "Bank Branches record/s found!");
    }
}