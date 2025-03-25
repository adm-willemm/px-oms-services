using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllCaseCategoryByChannelIdQueryHandler : IRequestHandler<GetAllCaseCategoryByChannelIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllCaseCategoryByChannelIdQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllCaseCategoryByChannelIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllCaseCategoryByChannelId(query.ChannelId);
        return OMSResponse.CustomExistsResponse(response.Adapt<List<CRMCaseCategoryDto>>());
    }
}