using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllActiveCaseChannelByReporterTypeIdQueryHandler : IRequestHandler<GetAllActiveCaseChannelByReporterTypeIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllActiveCaseChannelByReporterTypeIdQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllActiveCaseChannelByReporterTypeIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllActiveCaseChannelByReporterTypeId(query.ReporterTypeId);
        return OMSResponse.CustomExistsResponse(response.Adapt<List<CRMCaseChannelDto>>());
    }
}