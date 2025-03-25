using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetCRMCaseServiceTypeByIdHandler : IRequestHandler<GetCRMCaseServiceTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetCRMCaseServiceTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetCRMCaseServiceTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetCRMCaseServiceTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<CRMCaseServiceTypeDto>());
    }
}