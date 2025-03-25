using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllDesignationHandler : IRequestHandler<GetAllDesignationQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllDesignationHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllDesignationQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllDesignation();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<DesignationDto>>());
    }
}