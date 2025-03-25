using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetCRMCaseClassificationShortDescriptionsIncludingInternalQueryHandler : IRequestHandler<GetCRMCaseClassificationShortDescriptionsIncludingInternalQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetCRMCaseClassificationShortDescriptionsIncludingInternalQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetCRMCaseClassificationShortDescriptionsIncludingInternalQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetCRMCaseClassificationShortDescriptionsIncludingInternalAsync();
        return OMSResponse.CustomExistsResponse(response);
    }
}