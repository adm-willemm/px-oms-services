using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetDocumentCategoryByIdHandler : IRequestHandler<GetDocumentCategoryByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetDocumentCategoryByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetDocumentCategoryByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetDocumentCategoryById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<DocumentCategoryDto>());
    }
}