using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Company.Service.Command.RetailerNotes;

namespace OMS.WMS.Company.Service.Handler.RetailerNotes;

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
            return OMSResponse.CustomExistsResponse(response, CustomResponseMessages.NotFound("Retailer Note"));

        response.IsDeleted = true;
        response.IsActive = false;

        var result = await _noteService.UpdateRetailerNote(response);
            return OMSResponse.CustomResponse(result);
    }
}