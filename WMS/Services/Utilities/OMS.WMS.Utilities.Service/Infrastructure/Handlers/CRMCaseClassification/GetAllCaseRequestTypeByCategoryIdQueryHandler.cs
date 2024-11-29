using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllCaseRequestTypeByCategoryIdQueryHandler : IRequestHandler<GetAllCaseRequestTypeByCategoryIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllCaseRequestTypeByCategoryIdQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllCaseRequestTypeByCategoryIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllCaseRequestTypeByCategoryId(query.CategoryId);
        return OMSResponse.CustomExistsResponse(response.Adapt<List<CRMCaseRequestTypeDto>>());
    }
}