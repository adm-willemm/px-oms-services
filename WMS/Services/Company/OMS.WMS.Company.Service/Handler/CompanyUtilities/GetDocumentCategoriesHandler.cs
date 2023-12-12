using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.CompanyUtilities;
using OMS.WMS.Company.Service.Query.General;

namespace OMS.WMS.Company.Service.Handler.CompanyUtilities;

public class GetDocumentCategoriesHandler : IRequestHandler<GetDocumentCategoriesQuery, OMSResponse>
{
    private readonly IRepositoryService<DocumentCategory> _documentCategoryService;
    public GetDocumentCategoriesHandler(IRepositoryService<DocumentCategory> documentCategoryService)
    {
        _documentCategoryService = documentCategoryService;
    }

    public async Task<OMSResponse> Handle(GetDocumentCategoriesQuery query, CancellationToken cancellationToken)
    {
        var response = await _documentCategoryService.GetAsync(c => c.IsActive);
        return OMSResponse.CustomExistsResponse(response.Adapt<List<DocumentCategoryDto>>());
    }
}
