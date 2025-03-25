using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.BankBranch;
using OMS.WMS.Company.Service.Query.Contacts;

namespace OMS.WMS.Company.Service.Handler.Addresses;

public class GetBankBranchByIdHandler : IRequestHandler<GetBankBranchByIdQuery, OMSResponse>
{
    private readonly IBankBranchService _bankBranchService;
    public GetBankBranchByIdHandler(IBankBranchService bankBranchService)
    {
        _bankBranchService = bankBranchService;
    }

    public async Task<OMSResponse> Handle(GetBankBranchByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _bankBranchService.GetBankBranchById(query.Id);
        return OMSResponse.CustomExistsResponse(response);
    }
}