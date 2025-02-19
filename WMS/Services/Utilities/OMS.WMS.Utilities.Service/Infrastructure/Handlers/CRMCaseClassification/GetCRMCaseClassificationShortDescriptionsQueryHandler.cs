using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetCRMCaseClassificationShortDescriptionsQueryHandler : IRequestHandler<GetCRMCaseClassificationShortDescriptionsQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetCRMCaseClassificationShortDescriptionsQueryHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetCRMCaseClassificationShortDescriptionsQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetCRMCaseClassificationShortDescriptionsAsync();
        return OMSResponse.CustomExistsResponse(response);
    }
}