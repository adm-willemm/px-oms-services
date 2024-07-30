using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllVATTypeHandler : IRequestHandler<GetAllVATTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllVATTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllVATTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllVATType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<VATTypeDto>>());
    }
}