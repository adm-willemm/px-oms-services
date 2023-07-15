using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Utilities.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.Utilities.Api.Infrastructure.Commands;

public class CreateDocumentCommand : IRequest<SpResponse>
{
    public CreateDocumentInputModel CreateDocumentInputModel { get; }

    public CreateDocumentCommand(CreateDocumentInputModel model)
    {
        CreateDocumentInputModel = model;
    }
}
