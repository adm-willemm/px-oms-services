using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetDesignationByIdHandler : IRequestHandler<GetDesignationByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetDesignationByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetDesignationByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetDesignationById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<DesignationDto>());
    }
}