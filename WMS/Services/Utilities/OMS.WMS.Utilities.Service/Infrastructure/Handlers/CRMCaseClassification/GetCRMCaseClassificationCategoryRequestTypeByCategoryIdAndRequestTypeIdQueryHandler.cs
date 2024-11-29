using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetCRMCaseClassificationCategoryRequestTypeByCategoryIdAndRequestTypeIdQueryHandler : IRequestHandler<GetCRMCaseClassificationCategoryRequestTypeByCategoryIdAndRequestTypeIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetCRMCaseClassificationCategoryRequestTypeByCategoryIdAndRequestTypeIdQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetCRMCaseClassificationCategoryRequestTypeByCategoryIdAndRequestTypeIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetCRMCaseClassificationCategoryRequestTypeAsyncByCategoryIdAndRequestTypeId(query.CategoryId, query.RequestTypeId);
        return OMSResponse.CustomExistsResponse(response.Adapt<CRMCaseClassificationCategoryRequestTypeDto>());
    }
}