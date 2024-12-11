using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllActiveCaseRequestTypeByCategoryIdQueryHandler : IRequestHandler<GetAllActiveCaseRequestTypeByCategoryIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllActiveCaseRequestTypeByCategoryIdQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllActiveCaseRequestTypeByCategoryIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllActiveCaseRequestTypeByCategoryId(query.CategoryId);
        return OMSResponse.CustomExistsResponse(response.Adapt<List<CRMCaseRequestTypeDto>>());
    }
}