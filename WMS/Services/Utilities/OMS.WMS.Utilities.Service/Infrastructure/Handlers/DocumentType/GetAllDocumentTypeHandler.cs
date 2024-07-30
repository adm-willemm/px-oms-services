using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllDocumentTypeHandler : IRequestHandler<GetAllDocumentTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllDocumentTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllDocumentTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllDocumentType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<DocumentTypeDto>>());
    }
}