using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetApprovalTypeByIdHandler : IRequestHandler<GetApprovalTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetApprovalTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetApprovalTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetApprovalTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<ApprovalTypeDto>());
    }
}