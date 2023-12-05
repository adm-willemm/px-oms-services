namespace OMS.WMS.Utilities.Service.Infrastructure.Commands;

public class CreateDocumentCommand : IRequest<SpResponse>
{
    public CreateDocumentInputModel CreateDocumentInputModel { get; }

    public CreateDocumentCommand(CreateDocumentInputModel model)
    {
        CreateDocumentInputModel = model;
    }
}
