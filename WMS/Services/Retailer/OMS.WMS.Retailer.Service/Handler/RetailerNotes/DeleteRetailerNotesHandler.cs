using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Command.RetailerNotes;

namespace OMS.WMS.Retailer.Service.Handler.RetailerNotes;

public class DeleteRetailerNotesHandler : IRequestHandler<DeleteRetailerNotesCommand, OMSResponse>
{
    private readonly IRetailerNoteService _noteService;
    public DeleteRetailerNotesHandler(IRetailerNoteService noteService)
    {
        _noteService = noteService;
    }

    public async Task<OMSResponse> Handle(DeleteRetailerNotesCommand request, CancellationToken cancellationToken)
    {
        var response = await _noteService.GetRetailerNote(request.RetailerNoteId, request.RetailerId);
        if (response.IsNull())
            return OMSResponse.CustomExistsResponse(response);

        response.IsDeleted = true;
        response.IsActive = false;

        var result = await _noteService.UpdateRetailerNote(response);
        if (!result)
            return OMSResponse.CustomResponse(false, message: RetailerNoteServiceCustomMessages.RetailerNoteNotDeleted);

        return OMSResponse.SuccessResponse(response.Adapt<RetailerNoteDto>());
    }
}
