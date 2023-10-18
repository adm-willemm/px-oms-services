using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.RetailerNotes;

namespace OMS.WMS.Company.Service.Handler.RetailerNotes;

public class GetRetailerNotesHandler : IRequestHandler<GetRetailerNotesQuery, OMSResponse>
{
    private readonly IRetailerNoteService _retailerNoteService;
    public GetRetailerNotesHandler(IRetailerNoteService retailerNoteService)
    {
        _retailerNoteService = retailerNoteService;
    }

    public async Task<OMSResponse> Handle(GetRetailerNotesQuery request, CancellationToken cancellationToken)
    {
        var response = await _retailerNoteService.GetRetailerNotesByRetailerId(request.RetailerId);
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<List<RetailerNoteDto>>());
    }
}