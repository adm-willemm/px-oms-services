using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetBankAccountTypeByIdHandler : IRequestHandler<GetBankAccountTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetBankAccountTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetBankAccountTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetBankAccountTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<BankAccountTypeDto>());
    }
}