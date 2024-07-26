using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetTerminalTypeByIdHandler : IRequestHandler<GetTerminalTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetTerminalTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetTerminalTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetTerminalTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<TerminalTypeDto>());
    }
}