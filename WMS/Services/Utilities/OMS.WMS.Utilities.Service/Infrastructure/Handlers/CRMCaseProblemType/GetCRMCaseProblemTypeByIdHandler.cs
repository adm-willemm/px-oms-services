using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetCRMCaseProblemTypeByIdHandler : IRequestHandler<GetCRMCaseProblemTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetCRMCaseProblemTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetCRMCaseProblemTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetCRMCaseProblemTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<CRMCaseProblemTypeDto>());
    }
}