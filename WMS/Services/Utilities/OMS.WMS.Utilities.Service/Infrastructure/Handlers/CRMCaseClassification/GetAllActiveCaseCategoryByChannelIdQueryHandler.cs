using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllActiveCaseCategoryByChannelIdQueryHandler : IRequestHandler<GetAllActiveCaseCategoryByChannelIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllActiveCaseCategoryByChannelIdQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllActiveCaseCategoryByChannelIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllActiveCaseCategoryByChannelId(query.ChannelId);
        return OMSResponse.CustomExistsResponse(response.Adapt<List<CRMCaseCategoryDto>>());
    }
}