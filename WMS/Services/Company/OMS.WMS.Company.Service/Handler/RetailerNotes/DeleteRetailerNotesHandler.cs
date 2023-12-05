using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Company.Service.Command.RetailerNotes;

namespace OMS.WMS.Company.Service.Handler.RetailerNotes;

public class DeleteRetailerNotesHandler : IRequestHandler<DeleteRetailerNotesCommand, OMSResponse>
{
    private readonly IRetailerNoteService _noteService;
    public DeleteRetailerNotesHandler(IRetailerNoteService noteService)
    {
        _noteService = noteService;
    }

    public async Task<OMSResponse> Handle(DeleteRetailerNotesCommand command, CancellationToken cancellationToken)
    {
        var instance = await _noteService.GetRetailerNote(command.Id, command.CompanyId);
        if (instance.IsNull())
            return OMSResponse.CustomExistsResponse(instance.Adapt<RetailerNoteDto>(), "Retailer Note not found!");
       
        instance.IsDeleted = true;
        var result = await _noteService.UpdateRetailerNote(instance);
        
        return OMSResponse.CustomResponse(result);
    }
}