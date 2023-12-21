
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Enums;
using OMS.WMS.Utilities.Service.Models;
using OMS.WMS.Utilities.Service.Query;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetDocumentsByRefNoHandler : IRequestHandler<GetDocumentsByRefNoQuery, OMSResponse>
{
    private readonly Services.IDocumentService _documentService;

    public GetDocumentsByRefNoHandler(Services.IDocumentService documentService)
    {
        _documentService = documentService;
    }

    public async Task<OMSResponse> Handle(GetDocumentsByRefNoQuery command, CancellationToken cancellationToken)
    {
        var data = await _documentService.GetDocumentsByRefNo(command.referenceNo);
        return OMSResponse.CustomExistsResponse(data);
    }
    
}
