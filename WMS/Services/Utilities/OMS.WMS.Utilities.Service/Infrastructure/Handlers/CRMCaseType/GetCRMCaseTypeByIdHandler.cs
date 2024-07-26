using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetCRMCaseTypeByIdHandler : IRequestHandler<GetCRMCaseTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetCRMCaseTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetCRMCaseTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetCRMCaseTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<CRMCaseTypeDto>());
    }
}