using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllTerminalTypeHandler : IRequestHandler<GetAllTerminalTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllTerminalTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllTerminalTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllTerminalType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<TerminalTypeDto>>());
    }
}