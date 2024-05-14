using Mapster;
using OMS.WMS.Utilities.Service.Services;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class UpdateCompanyDocumentReferenceHandler : IRequestHandler<UpdateCompanyDocumentReferenceCommand, OMSResponse>
{
    private readonly IDocumentService _documentService;

    public UpdateCompanyDocumentReferenceHandler(IDocumentService documentService)
    {
        _documentService = documentService;
    }

    public async Task<OMSResponse> Handle(UpdateCompanyDocumentReferenceCommand command, CancellationToken cancellationToken)
    {
        var document = await _documentService.GetDocumentById(command.UpdateDocumentReferenceInputModel.DocumentId);
        if (document == null)
            return OMSResponse.CustomExistsResponse(false,"Could not find a Document record to update!");



        if (await _documentService.UpdateCompanyDocumentReference(command.UpdateDocumentReferenceInputModel.DocumentId, command.UpdateDocumentReferenceInputModel.DocumentId,
            command.UpdateDocumentReferenceInputModel.DocumentReference, command.UpdateDocumentReferenceInputModel.CreatedBy))
            return OMSResponse.SuccessResponse(true);

        return OMSResponse.CustomResponse(false);
    }
}