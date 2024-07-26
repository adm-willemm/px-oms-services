using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetSalesAreaByIdHandler : IRequestHandler<GetSalesAreaByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetSalesAreaByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetSalesAreaByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetSalesAreaById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<SalesAreaDto>());
    }
}