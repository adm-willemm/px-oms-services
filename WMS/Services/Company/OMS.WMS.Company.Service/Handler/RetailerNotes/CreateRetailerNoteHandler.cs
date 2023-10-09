using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Company.Data;
using OMS.WMS.Company.Service.Command.RetailerNotes;

namespace OMS.WMS.Company.Service.Handler.RetailerNotes;

public class CreateRetailerNoteHandler : IRequestHandler<CreateRetailerNoteCommand, OMSResponse>
{
    private readonly IRetailerNoteService _retailerNoteService;
    public CreateRetailerNoteHandler(IRetailerNoteService retailerNoteService)
    {
        _retailerNoteService = retailerNoteService;
    }
    public async Task<OMSResponse> Handle(CreateRetailerNoteCommand request, CancellationToken cancellationToken)
    {
        var response = await _retailerNoteService.CreateRetailerNote(request.CreateRetailerNoteRequest.ToRetailerNotesDb(request.RetailerId));

        if (response.IsNull())
            return OMSResponse.CustomResponse(false, response, RetailerNoteServiceCustomMessages.RetailerNoteNotCreated);

        return OMSResponse.SuccessResponse(response.Adapt<RetailerNoteDto>());
    }
}