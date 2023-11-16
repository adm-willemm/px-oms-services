

namespace OMS.WMS.Utilities.Service.Service
{
    public class DocumentManagementService : IDocumentManagementService
    {
        private readonly IMediator _mediator;

        public DocumentManagementService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<SpResponse> CreateDocumentAsync(CreateDocumentInputModel model)
        {
            var command = new CreateDocumentCommand(model);
            return await _mediator.Send(command);
        }
    }

}
