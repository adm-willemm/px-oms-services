using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllFinancialClassHandler : IRequestHandler<GetAllFinancialClassQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllFinancialClassHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllFinancialClassQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllFinancialClass();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<FinancialClassDto>>());
    }
}