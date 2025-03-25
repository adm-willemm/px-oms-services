using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetCRMCaseClassificationChannelCategoryByChannelIdAndCategoryIdQueryHandler : IRequestHandler<GetCRMCaseClassificationChannelCategoryByChannelIdAndCategoryIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetCRMCaseClassificationChannelCategoryByChannelIdAndCategoryIdQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetCRMCaseClassificationChannelCategoryByChannelIdAndCategoryIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetCRMCaseClassificationChannelCategoryAsyncByChannelIdAndCategoryId(query.ChannelId, query.CategoryId);
        return OMSResponse.CustomExistsResponse(response.Adapt<CRMCaseClassificationChannelCategoryDto>());
    }
}