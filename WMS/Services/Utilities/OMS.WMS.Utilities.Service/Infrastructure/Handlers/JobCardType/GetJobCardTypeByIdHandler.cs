using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetJobCardTypeByIdHandler : IRequestHandler<GetJobCardTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetJobCardTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetJobCardTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetJobCardTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<JobCardTypeDto>());
    }
}