using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetCRMCaseResolutionTypeByIdHandler : IRequestHandler<GetCRMCaseResolutionTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetCRMCaseResolutionTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetCRMCaseResolutionTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetCRMCaseResolutionTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<CRMCaseResolutionTypeDto>());
    }
}