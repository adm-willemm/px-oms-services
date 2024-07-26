using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetDocumentTypeByIdHandler : IRequestHandler<GetDocumentTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetDocumentTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetDocumentTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetDocumentTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<DocumentTypeDto>());
    }
}