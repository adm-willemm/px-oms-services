using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetKeyAccountOptionByIdHandler : IRequestHandler<GetKeyAccountOptionByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetKeyAccountOptionByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetKeyAccountOptionByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetKeyAccountOptionById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<KeyAccountOptionDto>());
    }
}