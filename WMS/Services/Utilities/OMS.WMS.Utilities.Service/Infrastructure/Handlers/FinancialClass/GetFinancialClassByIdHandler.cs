using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetFinancialClassByIdHandler : IRequestHandler<GetFinancialClassByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetFinancialClassByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetFinancialClassByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetFinancialClassById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<FinancialClassDto>());
    }
}