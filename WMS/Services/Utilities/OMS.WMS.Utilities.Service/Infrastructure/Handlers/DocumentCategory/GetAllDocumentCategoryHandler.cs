using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllDocumentCategoryHandler : IRequestHandler<GetAllDocumentCategoryQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllDocumentCategoryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllDocumentCategoryQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllDocumentCategory();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<DocumentCategoryDto>>());
    }
}