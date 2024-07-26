using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetGroupOptionByIdHandler : IRequestHandler<GetGroupOptionByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetGroupOptionByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetGroupOptionByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetGroupOptionById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<GroupOptionDto>());
    }
}