using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetCRMCaseClassificationReporterTypeChannelByReporterTypeIdAndChannelIdQueryHandler : IRequestHandler<GetCRMCaseClassificationReporterTypeChannelByReporterTypeIdAndChannelIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetCRMCaseClassificationReporterTypeChannelByReporterTypeIdAndChannelIdQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetCRMCaseClassificationReporterTypeChannelByReporterTypeIdAndChannelIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetCRMCaseClassificationReporterTypeChannelAsyncByReporterTypeIdAndChannelId(query.ReporterTypeId, query.ChannelId);
        return OMSResponse.CustomExistsResponse(response.Adapt<CRMCaseClassificationReporterTypeChannelDto>());
    }
}