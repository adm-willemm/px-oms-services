using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllCaseChannelByReporterTypeIdQueryHandler : IRequestHandler<GetAllCaseChannelByReporterTypeIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllCaseChannelByReporterTypeIdQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllCaseChannelByReporterTypeIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllCaseChannelByReporterTypeId(query.ReporterTypeId);
        return OMSResponse.CustomExistsResponse(response.Adapt<List<CRMCaseChannelDto>>());
    }
}