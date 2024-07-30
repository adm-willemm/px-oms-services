using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllBankAccountTypeHandler : IRequestHandler<GetAllBankAccountTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllBankAccountTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllBankAccountTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllBankAccountType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<BankAccountTypeDto>>());
    }
}