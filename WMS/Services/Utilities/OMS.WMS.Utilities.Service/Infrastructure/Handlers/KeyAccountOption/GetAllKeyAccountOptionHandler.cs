using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllKeyAccountOptionHandler : IRequestHandler<GetAllKeyAccountOptionQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllKeyAccountOptionHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllKeyAccountOptionQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllKeyAccountOption();
        return OMSResponse.CustomExistsResponse(response);
    }
}