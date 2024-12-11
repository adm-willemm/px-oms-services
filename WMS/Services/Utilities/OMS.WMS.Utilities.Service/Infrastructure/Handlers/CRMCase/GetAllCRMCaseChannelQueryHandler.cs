using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllCRMCaseChannelQueryHandler : IRequestHandler<GetAllCRMCaseChannelQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllCRMCaseChannelQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllCRMCaseChannelQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllCRMCaseChannelAsync();
        return OMSResponse.CustomExistsResponse(response);
    }
}