using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllActiveCRMCaseChannelQueryHandler : IRequestHandler<GetAllActiveCRMCaseChannelQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllActiveCRMCaseChannelQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllActiveCRMCaseChannelQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllActiveCRMCaseChannelAsync();
        return OMSResponse.CustomExistsResponse(response);
    }
}