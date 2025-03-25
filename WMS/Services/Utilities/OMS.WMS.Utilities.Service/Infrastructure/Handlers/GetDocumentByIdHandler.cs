
using Azure;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Enums;
using OMS.WMS.Utilities.Service.Models;
using OMS.WMS.Utilities.Service.Query;
using Mapster;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetDocumentByIdHandler : IRequestHandler<GetDocumentByIdQuery, OMSResponse>
{
    private readonly Services.IDocumentService _documentService;

    public GetDocumentByIdHandler(Services.IDocumentService documentService)
    {
        _documentService = documentService;
    }

    public async Task<OMSResponse> Handle(GetDocumentByIdQuery command, CancellationToken cancellationToken)
    {
        var response = await _documentService.GetDocumentById(command.documentId);
        var data = response.Adapt<BuildingBlocks.Domain.Models.DocumentDto>();
        return OMSResponse.CustomExistsResponse(data);
    }
    
}
