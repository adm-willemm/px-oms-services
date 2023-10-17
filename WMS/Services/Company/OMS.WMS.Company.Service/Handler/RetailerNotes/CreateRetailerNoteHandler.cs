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
    public async Task<OMSResponse> Handle(CreateRetailerNoteCommand request, CancellationToken cancellationToken)
    {
        var retailerNoteRequest = request.CreateRetailerNoteRequest;
        var retailer = await _retailerService.GetRetailerById(retailerNoteRequest.RetailerId);
        if (retailer.IsNull())
            return OMSResponse.CustomExistsResponse(retailer, CustomResponseMessages.NotFound("Retailer Profile"));
        
        var response = await _retailerNoteService.CreateRetailerNote(retailerNoteRequest.Adapt<RetailerNote>());
        if (response.IsNull())
            return OMSResponse.CustomResponse(false);
        return OMSResponse.SuccessResponse(JsonConverterExtension.ReformedJson(response).Adapt<RetailerNoteDto>());
    }
}