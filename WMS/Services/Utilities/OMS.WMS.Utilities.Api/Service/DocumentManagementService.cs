using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.Utilities.Api.Contract;
using OMS.WMS.Utilities.Api.Infrastructure.Commands;
using OMS.WMS.Utilities.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.Utilities.Api.Service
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
