using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Company.Service.Command.RetailerNotes;

namespace OMS.WMS.Company.Service.Handler.RetailerNotes;

public class UpdateRetailerNoteHandler : IRequestHandler<UpdateRetailerNoteCommand, OMSResponse>
{
    private readonly IRetailerNoteService _noteService;
    public UpdateRetailerNoteHandler(IRetailerNoteService noteService)
    {
        _noteService = noteService;
    }

    public async Task<OMSResponse> Handle(UpdateRetailerNoteCommand command, CancellationToken cancellationToken)
    {
        if(await _noteService.GetRetailerNote(command.model.Id, command.model.RetailerId) == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Retailer Note record to update!");

        if(await _noteService.UpdateRetailerNote(command.model.Adapt<RetailerNote>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}