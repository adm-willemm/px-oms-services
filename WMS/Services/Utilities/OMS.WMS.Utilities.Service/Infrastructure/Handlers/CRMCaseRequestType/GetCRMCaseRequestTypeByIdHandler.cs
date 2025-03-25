using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetCRMCaseRequestTypeByIdHandler : IRequestHandler<GetCRMCaseRequestTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetCRMCaseRequestTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetCRMCaseRequestTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetCRMCaseRequestTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<CRMCaseRequestTypeDto>());
    }
}