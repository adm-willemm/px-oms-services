using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.RetailerNotes;

namespace OMS.WMS.Company.Service.Handler.RetailerNotes;

public class CreateRetailerNoteHandler : IRequestHandler<CreateRetailerNoteCommand, OMSResponse>
{
    private readonly IRetailerNoteService _retailerNoteService;
    private readonly IRetailerService _retailerService;
    public CreateRetailerNoteHandler(IRetailerNoteService retailerNoteService, IRetailerService retailerService)
    {
        _retailerNoteService = retailerNoteService;
        _retailerService = retailerService;
    }
    public async Task<OMSResponse> Handle(CreateRetailerNoteCommand command, CancellationToken cancellationToken)
    {
        var instance = await _retailerNoteService.CreateRetailerNote(command.model.Adapt<RetailerNote>());
        if (instance.IsNull())
            return OMSResponse.SuccessResponse(instance.Adapt<RetailerNoteDto>());

        return OMSResponse.CustomResponse(false);
    }
}