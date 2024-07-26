using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetVATTypeByIdHandler : IRequestHandler<GetVATTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetVATTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetVATTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetVATTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<VATTypeDto>());
    }
}