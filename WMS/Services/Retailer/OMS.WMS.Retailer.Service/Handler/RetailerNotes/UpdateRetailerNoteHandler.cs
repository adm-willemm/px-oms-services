using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Service.Command.RetailerNotes;

namespace OMS.WMS.Retailer.Service.Handler.RetailerNotes;

public class UpdateRetailerNoteHandler : IRequestHandler<UpdateRetailerNoteCommand, OMSResponse>
{
    private readonly IRetailerNoteService _noteService;
    public UpdateRetailerNoteHandler(IRetailerNoteService noteService)
    {
        _noteService = noteService;
    }

    public async Task<OMSResponse> Handle(UpdateRetailerNoteCommand request, CancellationToken cancellationToken)
    {
        var notesRequest = request.UpdateRetailerNoteRequest;
        var response = await _noteService.GetRetailerNote(notesRequest.RetailerNoteId, request.RetailerId);

        if (response.IsNull())
            return OMSResponse.CustomExistsResponse(response);

        response.Description = notesRequest.Description;
        var result = await _noteService.UpdateRetailerNote(response);

        if (!result)
            return OMSResponse.CustomResponse(false, message: RetailerNoteServiceCustomMessages.RetailerNoteNotUpdated);
        return OMSResponse.SuccessResponse(response.Adapt<RetailerNoteDto>());
    }
}