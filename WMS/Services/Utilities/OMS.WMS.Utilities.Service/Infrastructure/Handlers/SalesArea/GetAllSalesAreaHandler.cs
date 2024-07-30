using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllSalesAreaHandler : IRequestHandler<GetAllSalesAreaQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllSalesAreaHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllSalesAreaQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllSalesArea();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<SalesAreaDto>>());
    }
}