using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllActiveCRMCaseSourceQueryHandler : IRequestHandler<GetAllActiveCRMCaseSourceQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllActiveCRMCaseSourceQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllActiveCRMCaseSourceQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllActiveCRMCaseSourceAsync();
        return OMSResponse.CustomExistsResponse(response);
    }
}