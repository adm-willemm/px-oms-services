using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllGroupOptionHandler : IRequestHandler<GetAllGroupOptionQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllGroupOptionHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllGroupOptionQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllGroupOption();
        return OMSResponse.CustomExistsResponse(response);
    }
}