using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.CompanyUtilities;
using OMS.WMS.Company.Service.Query.General;

namespace OMS.WMS.Company.Service.Handler.CompanyUtilities;

public class GetDocumentTypesHandler : IRequestHandler<GetDocumentTypesQuery, OMSResponse>
{
    private readonly IRepositoryService<DocumentType> _documentTypeService;
    public GetDocumentTypesHandler(IRepositoryService<DocumentType> documentTypeService)
    {
        _documentTypeService = documentTypeService;
    }

    public async Task<OMSResponse> Handle(GetDocumentTypesQuery query, CancellationToken cancellationToken)
    {
        var response = await _documentTypeService.GetAsync(c => c.IsActive);
        return OMSResponse.CustomExistsResponse(response.Adapt<List<DocumentCategoryDto>>());
    }
}
