using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllCRMCaseSourceQueryHandler : IRequestHandler<GetAllCRMCaseSourceQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllCRMCaseSourceQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllCRMCaseSourceQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllCRMCaseSourceAsync();
        return OMSResponse.CustomExistsResponse(response);
    }
}