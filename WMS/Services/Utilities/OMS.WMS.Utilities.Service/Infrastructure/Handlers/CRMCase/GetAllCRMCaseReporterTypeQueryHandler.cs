using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllCRMCaseReporterTypeQueryHandler : IRequestHandler<GetAllCRMCaseReporterTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllCRMCaseReporterTypeQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllCRMCaseReporterTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllCRMCaseReporterTypeAsync();
        return OMSResponse.CustomExistsResponse(response);
    }
}