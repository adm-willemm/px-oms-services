using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllActiveCRMCaseReporterTypeQueryHandler : IRequestHandler<GetAllActiveCRMCaseReporterTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllActiveCRMCaseReporterTypeQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllActiveCRMCaseReporterTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllActiveCRMCaseReporterTypeAsync();
        return OMSResponse.CustomExistsResponse(response);
    }
}