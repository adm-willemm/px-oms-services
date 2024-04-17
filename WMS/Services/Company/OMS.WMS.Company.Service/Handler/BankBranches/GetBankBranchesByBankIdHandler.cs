using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.BankBranch;
using OMS.WMS.Company.Service.Query.Contacts;

namespace OMS.WMS.Company.Service.Handler.Addresses;

public class GetBankBranchesByBankIdHandler : IRequestHandler<GetBankBranchesByBankIdQuery, OMSResponse>
{
    private readonly IBankBranchService _bankBranchService;
    public GetBankBranchesByBankIdHandler(IBankBranchService bankBranchService)
    {
        _bankBranchService = bankBranchService;
    }

    public async Task<OMSResponse> Handle(GetBankBranchesByBankIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _bankBranchService.GetBankBranchesByBankId(query.BankId);
        return OMSResponse.CustomExistsResponse(response);
    }
}