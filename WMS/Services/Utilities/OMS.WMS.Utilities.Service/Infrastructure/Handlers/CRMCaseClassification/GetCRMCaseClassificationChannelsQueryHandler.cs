using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetCRMCaseClassificationChannelsQueryHandler : IRequestHandler<GetCRMCaseClassificationChannelsQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetCRMCaseClassificationChannelsQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetCRMCaseClassificationChannelsQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetCRMCaseClassificationChannelsAsync();
        return OMSResponse.CustomExistsResponse(response);
    }
}