using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetCRMCaseClassificationByFilterQueryHanlder : IRequestHandler<GetCRMCaseClassificationByFilterQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetCRMCaseClassificationByFilterQueryHanlder(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetCRMCaseClassificationByFilterQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetCRMCaseClassificationByFilterAsync(query.filter);
        return OMSResponse.CustomExistsResponse(response);
    }
}