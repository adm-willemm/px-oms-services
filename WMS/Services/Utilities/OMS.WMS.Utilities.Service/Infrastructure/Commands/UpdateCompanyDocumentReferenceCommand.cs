namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public class UpdateCompanyDocumentReferenceCommand : IRequest<OMSResponse>
{
    public UpdateDocumentReferenceInputModel UpdateDocumentReferenceInputModel { get; }

    public UpdateCompanyDocumentReferenceCommand(UpdateDocumentReferenceInputModel model)
    {
        UpdateDocumentReferenceInputModel = model;
    }
}
